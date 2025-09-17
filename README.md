# Character Controller Features

## Movement States
- Idle State
- Walk State
- Run State
- Crouch State
- Jump State
- In Air State
- Slide State
- Dash State

## Movement Mechanics
- Variable movement speeds per state
- Smooth acceleration and deceleration
- Camera-relative movement direction
- Slope-based movement adjustments
- Ground stability detection

## Jump System
- Ground jumping
- Multi-jump (air jumps)
- Coyote time jumping
- Jump buffering
- Variable jump height and timing
- Jump cooldown system

## Slide System
- Ground slide with speed boost
- Air slide capability
- Slope angle detection
- Uphill slide cancellation
- Slide duration timer
- Slide cooldown system

## Dash System
- Multi-dash support
- Dash direction locking
- Dash cooldown and recharge
- Air dash capability
- Input disabling during dash
- Dash chaining

## Crouch System
- Capsule resize on crouch
- Ceiling obstruction detection
- Crouch movement speed
- Smooth crouch transitions

## Camera System
- Mouse look controls
- Camera bobbing during movement
- Camera tilting based on input
- Dynamic FOV changes per state
- Camera position adjustments for crouch/slide
- Camera shake system

## State Machine
- Clean state transitions
- State-specific input handling
- State-specific update logic
- Debug state display

## Input System
- WASD movement
- Mouse look
- Left Shift for run toggle
- Left Control for crouch/slide
- Spacebar for jump
- F key for dash
- Escape for mouse toggle

## Physics Integration
- Kinematic Character Controller integration
- Ground detection and stability
- Collision handling
- Gravity application
- Slope angle calculations

## Special Features
- Jumppad interaction system
- Movement speed curves
- Variable gravity (jump vs fall)
- Timer-based cooldown systems
- Debug GUI display
- Audio and visual effect integration
