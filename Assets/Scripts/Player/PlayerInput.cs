using System.Collections.Generic;
using GameDevTV.RTS.EventBus;
using GameDevTV.RTS.Events;
using GameDevTV.RTS.Units;
using GameDevTV.RTS.Commands;
//using Unity.Android.Gradle.Manifest;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using System;
using UnityEngine.EventSystems;


namespace GameDevTV.RTS.Player{
// The player's hands: camera controls, selecting units (click / drag box / shift),
// and issuing commands (right-click, or a UI button followed by a left-click).
// selectedUnits is kept in sync through the Bus select/deselect events.
public class PlayerInput : MonoBehaviour
{
    [SerializeField] private Rigidbody cameraTarget;
    [SerializeField] private CinemachineCamera cinemachineCamera;
    [SerializeField] LayerMask selectableUnitsLayers,groundLayer;
    [SerializeField] private new Camera camera;

    [SerializeField] CameraConfig cameraConfig;
    [SerializeField] RectTransform selectionBox;
    List<ISelectable> selectedUnits = new(12);
    HashSet<AbstractUnit> aliveUnits  = new (100);
    HashSet<ISelectable> addedUnits = new(25);
    private RTSControls controls;
    ActionBase activeAction;
    private CinemachineFollow cinemachineFollow;
    bool wasMouseDownOnUI;

    private Vector3 startFlatOffset;
    Vector2 startingMousePosition; 
    private float yaw;
    private float currentHeight;
    private float targetHeight;
    private float startHeight;

        private void Awake()
    {
        controls = new RTSControls();
        if(camera == null)
            {
                camera = Camera.main;
            }
        if (cinemachineCamera == null)
        {
            cinemachineCamera = FindFirstObjectByType<CinemachineCamera>();
        }
        if (!cinemachineCamera.TryGetComponent(out cinemachineFollow))
        {
            Debug.LogError("No cinemachine follow");
            enabled = false;
            return;
        }

        Vector3 start = cinemachineFollow.FollowOffset;
        startFlatOffset = new Vector3(start.x, 0f, start.z);
        currentHeight = start.y;
        targetHeight = start.y;
        startHeight = start.y;
        Bus<UnitSelectedEvent>.OnEvent += HandleUnitSelected;
        Bus<UnitDeselectedEvent>.OnEvent += HandleUnitDeselected;
        Bus<UnitpSpawnedEvent>.OnEvent += HandleUnitSpawned;
        Bus<ActionSelectedEvent>.OnEvent += HandleActionSelected;
    }

        // A UI command button was pressed: remember it, wait for a ground click
        // (or run it straight away if it doesn't need one)
        private void HandleActionSelected(ActionSelectedEvent evt)
        {
            activeAction = evt.Action;
            if (!activeAction.RequiresClickToActivate)
            {
                ActivateAction(new RaycastHit());
            }
        }

        private void HandleUnitSpawned(UnitpSpawnedEvent evt)
        {
            aliveUnits.Add(evt.Unit);
        }

        private void HandleUnitDeselected(UnitDeselectedEvent evt)
        {
            selectedUnits.Remove(evt.Unit);
        }

        private void HandleUnitSelected(UnitSelectedEvent evt)
        {
            //handle selection
            selectedUnits.Add(evt.Unit);
        }

        private void OnEnable()
    {
        controls.Camera.Enable();
    }

    private void OnDisable()
    {
        controls.Camera.Disable();
    }
        void OnDestroy()
        {
            Bus<UnitSelectedEvent>.OnEvent -= HandleUnitSelected;
            Bus<UnitDeselectedEvent>.OnEvent -= HandleUnitDeselected;
            Bus<UnitpSpawnedEvent>.OnEvent  -= HandleUnitSpawned;
            Bus<ActionSelectedEvent>.OnEvent -= HandleActionSelected;
        }

        private void Update()
    {
        HandleRotation();
        HandleZooming();
        HandlePanning();
        HandleRightClick();
        HandleDragSelect();
        ApplyFollowOffset();
    }
    void HandleDragSelect()
    {
            if(selectionBox == null){return;}
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                //enable UI 
                //store start position
                HandleMouseDown();
            }
            else if(Mouse.current.leftButton.isPressed && !Mouse.current.leftButton.wasPressedThisFrame)
            {
                //resize selection box
              HandleMouseDrag();
            }
            else if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                HandleMouseUp();
            }
        }

       // Left button released: either issue the active command, or finish selecting units
       private void HandleMouseUp()
{
    if (wasMouseDownOnUI || activeAction != null)
    {
        // Clicks on the UI must not touch the selection; with an action active, the click issues it
        if (!wasMouseDownOnUI) { HandleLeftClick(); }
        selectionBox.gameObject.SetActive(false);
        return;
    }
    if(!wasMouseDownOnUI&& activeAction == null && !Keyboard.current.shiftKey.isPressed)
            {
                DeselectAllUnits();
            }
    if (controls.Camera.MultiSelect.IsPressed())
    {
        ShiftSelect();
    }
    else
    {
        DeselectAllUnits();
        HandleLeftClick();
        foreach (ISelectable unit in addedUnits)
        {
            unit.Select();
        }
    }
    selectionBox.gameObject.SetActive(false);
}

        private void HandleMouseDrag()
        {
            if(activeAction != null || wasMouseDownOnUI)
            {
                return;
            }
            Bounds selectionBoxBounds = ResizeSelectionBox();
            foreach (AbstractUnit unit in aliveUnits)
            {
                Vector2 unitPosition = camera.WorldToScreenPoint(unit.transform.position);
                if (selectionBoxBounds.Contains(unitPosition))
                {
                    addedUnits.Add(unit);
                }
            }
        }

        private void HandleMouseDown()
        {
            selectionBox.sizeDelta = Vector2.zero;
            selectionBox.gameObject.SetActive(true);
            startingMousePosition = Mouse.current.position.ReadValue();
            addedUnits.Clear();
            wasMouseDownOnUI = EventSystem.current.IsPointerOverGameObject(); 
        }

        void ShiftSelect()
{
    foreach (ISelectable unit in addedUnits)
    {
        if (selectedUnits.Contains(unit))
            unit.Deselect();
        else
            unit.Select();
    }
}
    private void DeselectAllUnits()
        {
            ISelectable[] currentlySelectedUnits = selectedUnits.ToArray();
            foreach(ISelectable selectable in currentlySelectedUnits)
            {
                selectable.Deselect();
            }
        }

        private Bounds ResizeSelectionBox()
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();
            float width = mousePosition.x - startingMousePosition.x;
            float height = mousePosition.y - startingMousePosition.y;
            selectionBox.anchoredPosition = startingMousePosition + new Vector2(width / 2, height / 2);
            selectionBox.sizeDelta = new Vector2(Mathf.Abs(width), Mathf.Abs(height));
            return new Bounds(selectionBox.anchoredPosition,selectionBox.sizeDelta);
        }

        // Right-click on ground: each selected unit runs its first command that CanHandle it (usually Move)
        void HandleRightClick()
    {
        if(selectedUnits.Count == 0 ){return;}
        if (camera == null) { return; }
        if (!Mouse.current.rightButton.wasReleasedThisFrame) { return; }
        Ray cameraRay = camera.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (Physics.Raycast(cameraRay, out RaycastHit hit, float.MaxValue,groundLayer))
        {
          
            List<AbstractUnit> abstractUnits = new List<AbstractUnit>(selectedUnits.Count);
            foreach(ISelectable selectable in selectedUnits)
                {
                    if(selectable is AbstractUnit unit)
                    {
                        abstractUnits.Add(unit);
                    }
                }

            for(int i = 0;i<abstractUnits.Count;i++)
                {
                    CommandContext commandContext = new CommandContext(abstractUnits[i],hit,i);
                    foreach(ICommand command in abstractUnits[i].AvailableCommands)
                    {
                        if(command.CanHandle(commandContext)){
                            command.Handle(commandContext);
                            break;
                        }
                    }
                 
                }
        }
    }
    // Single click: with no command active, pick the unit under the cursor;
    // with a command active, run it at the clicked ground point
    void HandleLeftClick()
    {
        if (camera == null) { return; }

        // Big box means it was a drag, not a click
        if (selectionBox.sizeDelta.sqrMagnitude > 100f) { return; }

        Ray cameraRay = camera.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (activeAction == null && Physics.Raycast(cameraRay, out RaycastHit hit, float.MaxValue, selectableUnitsLayers))
        {
            ISelectable selectable = hit.collider.GetComponentInParent<ISelectable>();
            if (selectable != null)
            {
                addedUnits.Add(selectable);
            }
            
        }
            else if (activeAction != null && Physics.Raycast(cameraRay, out hit, float.MaxValue, groundLayer)&& !EventSystem.current.IsPointerOverGameObject())
            {
                ActivateAction(hit);
            }
        }

        // Run the active command for every selected unit, then clear it
        private void ActivateAction(RaycastHit hit)
        {
            List<AbstractCommandable> abstractCommandables = new(selectedUnits.Count);
            foreach (ISelectable selectedUnit in selectedUnits)
            {
                if (selectedUnit is AbstractCommandable unit)
                {
                    abstractCommandables.Add(unit);
                }
            }
            for (int i = 0; i < abstractCommandables.Count; i++)
            {
                CommandContext context = new(abstractCommandables[i], hit, i);
                activeAction.Handle(context);
            }
            activeAction = null;
        }

        private void HandleRotation()
    {
        float rotateAmt = controls.Camera.Rotate.ReadValue<float>();
        yaw = Mathf.Repeat(yaw + rotateAmt * cameraConfig.RotationSpeed* Time.deltaTime, 360f);
    }

    private void HandleZooming()
    {
        float zoomAmt = Mathf.Clamp(controls.Camera.Zoom.ReadValue<Vector2>().y, -1f, 1f);

        if (Mathf.Abs(zoomAmt) > 0.01f)
        {
            targetHeight = Mathf.Clamp(targetHeight - zoomAmt * cameraConfig.ZoomStep, cameraConfig.MaxZoomIn, cameraConfig.MaxZoomOut);
        }

        currentHeight = Mathf.Lerp(currentHeight, targetHeight, 1f - Mathf.Exp(-cameraConfig.ZoomSpeed * Time.deltaTime));
    }

private void HandlePanning()
{
    Vector2 input = controls.Camera.Move.ReadValue<Vector2>();
    Vector2 mouseMove = GetMouseMoveAmount();

    Vector3 move = new Vector3(
        input.x * cameraConfig.KeyboardRightPanSpeed + mouseMove.x,
        0f,
        input.y * cameraConfig.KeyboardForwardPanSpeed + mouseMove.y);

    move = Quaternion.Euler(0f, yaw, 0f) * move;
    cameraTarget.linearVelocity = move;
}

 private void ApplyFollowOffset()
{
    Vector3 flat = Quaternion.Euler(0f, yaw, 0f) * startFlatOffset;
    float scale = currentHeight / startHeight;
    cinemachineFollow.FollowOffset = new Vector3(flat.x * scale, currentHeight, flat.z * scale);
}
    Vector2 GetMouseMoveAmount()
    {
        Vector2 moveAmt = Vector2.zero;

        // Edge panning can be switched off in the config
        if (!cameraConfig.EnableEdgePan) { return moveAmt; }

        // Mouse position in pixels; (0,0) is the bottom-left corner of the screen
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        int screenWidth = Screen.width;
        int screenHeight = Screen.height;

        // Left edge: close to x = 0
        if (mousePosition.x <= cameraConfig.EdgePanSize)
        {
            moveAmt.x -= cameraConfig.MousePanSpeed;
        }

        // Right edge: close to x = screen width
        if (mousePosition.x >= screenWidth - cameraConfig.EdgePanSize)
        {
            moveAmt.x += cameraConfig.MousePanSpeed;
        }

        // Top edge: close to y = screen height
        if (mousePosition.y >= screenHeight - cameraConfig.EdgePanSize)
        {
            moveAmt.y += cameraConfig.MousePanSpeed;
        }

        // Bottom edge: close to y = 0
        if (mousePosition.y <= cameraConfig.EdgePanSize)
        {
            moveAmt.y -= cameraConfig.MousePanSpeed;
        }

        return moveAmt;
    }
}
}