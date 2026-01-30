# Feature Specification: Maintenance Registration Back Button

**Feature Branch**: `005-maintenance-back-button`  
**Created**: 2025-01-16  
**Status**: Draft  
**Input**: User description: "As a user, I want an easy way to return to the initial screen (license plate search/entry) after successfully adding maintenance for a vehicle or realizing I selected the wrong vehicle"

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Correct Vehicle Selection Error (Priority: P1)

A user searches for a vehicle by entering license plate "AA-11-BB" and is shown the maintenance registration form. However, the user realizes they made a typo and actually meant to search for "AA-11-CC". The user needs a quick way to return to the license plate search screen to correct their mistake without completing the maintenance form or navigating away from the page.

**Why this priority**: This is the primary use case that addresses user errors during vehicle selection. Without this capability, users may register maintenance for the wrong vehicle or need to refresh the page, resulting in poor user experience and potential data errors.

**Independent Test**: Can be fully tested by entering a license plate, verifying the maintenance form appears, clicking the "Terug" button, and confirming the user is returned to the initial license plate search screen with a cleared form.

**Acceptance Scenarios**:

1. **Given** the user has searched for and selected a vehicle (license plate search completed), **When** the user clicks the "Terug" button, **Then** the page returns to the initial state showing the license plate search input field
2. **Given** the user is viewing the maintenance registration form for a selected vehicle, **When** the user clicks the "Terug" button, **Then** all vehicle selection data is cleared and no vehicle is displayed
3. **Given** the user has partially filled in maintenance details for a vehicle, **When** the user clicks the "Terug" button, **Then** all maintenance form data is cleared and the user returns to the license plate search screen
4. **Given** the user is on the initial license plate search screen, **When** the user observes the page, **Then** no "Terug" button is visible (it only appears after vehicle selection)

---

### User Story 2 - Register Multiple Vehicles Sequentially (Priority: P2)

A user successfully completes maintenance registration for one vehicle (e.g., license plate "K-445-PD") and sees a success message. The user needs to register maintenance for another vehicle immediately afterward. Instead of navigating away or refreshing the page, the user clicks "Terug" to return to the license plate search screen to begin a new maintenance registration.

**Why this priority**: This supports efficient workflow for users who need to register maintenance for multiple vehicles in succession, a common scenario in garage operations. It improves productivity by allowing quick transitions between registrations without unnecessary navigation.

**Independent Test**: Can be fully tested by completing a full maintenance registration, verifying the success message appears, clicking "Terug", and confirming the user can immediately search for and register maintenance for a different vehicle.

**Acceptance Scenarios**:

1. **Given** the user has successfully registered maintenance and sees a success message, **When** the user clicks the "Terug" button, **Then** the success message is cleared and the page returns to the initial license plate search screen
2. **Given** the user has returned to the license plate search screen after a successful registration, **When** the user enters a new license plate and searches, **Then** the system displays the new vehicle's maintenance form without any data from the previous registration
3. **Given** the user clicks "Terug" after successful registration, **When** the user returns to the license plate search screen, **Then** the license plate search input is empty and ready for new input

---

### User Story 3 - Quick Exit from Maintenance Registration (Priority: P3)

A user searches for a vehicle and the maintenance registration form appears, but the user realizes they don't actually need to register any maintenance at this time. The user wants a clear, visible way to exit the maintenance registration flow and return to the starting point.

**Why this priority**: While less critical than error correction (P1) or multi-vehicle workflow (P2), this improves overall user experience by providing a clear exit path. It prevents user frustration and reduces the likelihood of accidental data entry.

**Independent Test**: Can be fully tested by searching for a vehicle, confirming the maintenance form appears, clicking "Terug" without entering any data, and verifying the user returns to the initial state.

**Acceptance Scenarios**:

1. **Given** the user is viewing the maintenance registration form for a selected vehicle, **When** the user clicks the "Terug" button without entering any maintenance data, **Then** the user returns to the license plate search screen with no data entered
2. **Given** the user is viewing the maintenance registration form, **When** the user looks for a way to exit without registering maintenance, **Then** the "Terug" button is clearly visible and accessible

---

### Edge Cases

- **Submission in progress**: When a maintenance registration submission is in progress, the "Terug" button MUST be disabled (visually and functionally) OR display a loading state to prevent navigation. Once submission completes (success or failure), the button becomes active again and allows normal navigation behavior.
- **Unsaved changes**: When the user has entered any data in the maintenance form and clicks "Terug", system displays confirmation dialog "U heeft niet-opgeslagen wijzigingen. Weet u zeker dat u terug wilt?" with "Ja" (confirm navigation, discard changes) and "Nee" (cancel, remain on form) buttons. If user clicks "Ja", all data is cleared and user returns to license plate search. If user clicks "Nee", dialog closes and user remains on the maintenance form with data intact.
- **Validation error state**: When the user clicks "Terug" while validation errors are displayed, all validation errors are cleared and the user returns to the license plate search screen without confirmation dialog (treated same as successful navigation).
- **Browser back button**: When the user uses the browser back button instead of the "Terug" button, the system MUST behave identically: display the same unsaved changes confirmation dialog if data exists, perform the same state clearing, and return to the license plate search screen. Browser navigation events MUST be intercepted to match "Terug" button behavior.
- What happens if the user clicks "Terug" immediately after vehicle search completes but before the form fully renders?

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: System MUST provide a "Terug" (Back) button that is visible when a vehicle has been selected and the maintenance registration form is displayed
- **FR-002**: System MUST NOT display the "Terug" button when the user is on the initial license plate search screen (no vehicle selected)
- **FR-003**: System MUST clear all selected vehicle information when the "Terug" button is clicked
- **FR-004**: System MUST detect when any user-editable field in the maintenance form (work description, date, costs, notes, etc.) contains unsaved data and display confirmation dialog "U heeft niet-opgeslagen wijzigingen. Weet u zeker dat u terug wilt?" with "Ja"/"Nee" buttons before clearing data
- **FR-004a**: System MUST clear all maintenance form data only after user confirms "Ja" in the unsaved changes dialog, or immediately if form is empty
- **FR-005**: System MUST return the user to the initial page state showing the license plate search input when the "Terug" button is clicked
- **FR-006**: System MUST clear any success messages when the "Terug" button is clicked after successful maintenance registration
- **FR-007**: System MUST clear any validation error messages when the "Terug" button is clicked and return to license plate search screen without requiring confirmation (even if form has unsaved changes with errors)
- **FR-008**: The "Terug" button MUST be clearly visible and positioned in a consistent, accessible location on the page
- **FR-009**: System MUST reset the license plate search input to empty when the "Terug" button is clicked
- **FR-010**: System MUST allow immediate new vehicle search after clicking "Terug" without page reload
- **FR-011**: System MUST disable the "Terug" button (or show loading state) when a maintenance registration submission is in progress, and re-enable it only after submission completes (success or failure)
- **FR-012**: System MUST intercept browser back button navigation events and apply identical behavior as the "Terug" button: display unsaved changes confirmation dialog when form data exists, clear all state upon confirmation, and return to license plate search screen

### Key Entities

- **Page State**: Represents the current state of the maintenance registration page (initial search state vs. vehicle selected state vs. post-registration state)
- **Selected Vehicle**: Represents the currently selected vehicle for maintenance registration (includes license plate and vehicle details)
- **Maintenance Form Data**: Represents all data entered in the maintenance registration form (work description, costs, dates, etc.)

## Clarifications

### Session 2026-01-29

- Q: How should the system handle unsaved changes when the user clicks "Terug"? → A: Show confirmation dialog "U heeft niet-opgeslagen wijzigingen. Weet u zeker dat u terug wilt?" with Ja/Nee buttons
- Q: Form change detection scope - which fields should trigger unsaved changes warning? → A: All user-editable fields (work description, date, costs, notes, etc.)
- Q: What happens when the user clicks "Terug" while a maintenance registration submission is in progress? → A: Block "Terug" action until submission completes (disable button or show loading state), then allow navigation
- Q: How should the system behave when the user clicks "Terug" while validation errors are displayed in the maintenance form? → A: Clear all validation errors and return to license plate search without confirmation (same as successful navigation)
- Q: Browser back button behavior - should it behave identically to the "Terug" button or should it have standard browser behavior? → A: Browser back button behaves identically to "Terug" button (same confirmation for unsaved changes, same state clearing)

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Users can return to the license plate search screen from the maintenance registration form in a single click
- **SC-002**: 100% of vehicle selection data and maintenance form data is cleared when "Terug" is clicked
- **SC-003**: Users can successfully register maintenance for multiple vehicles in sequence without page navigation or refresh
- **SC-004**: The "Terug" button is visible and accessible within 2 seconds of vehicle selection completion
- **SC-005**: Zero data persistence or cross-contamination between sequential maintenance registrations after using "Terug"
