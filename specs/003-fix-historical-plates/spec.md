# Bug Specification: Historical Dutch License Plate Validation

**Feature Branch**: `003-fix-historical-plates`  
**Created**: 2025-01-24  
**Status**: Draft  
**Bug Type**: Validation Error  
**Affected Feature**: 002-dutch-plate-formatting  
**Severity**: High  
**Input**: User description: "The license plate K-445-PD is being rejected by the validation system, but it is a valid Dutch license plate. Pattern: X-999-XX (1 letter, 3 numbers, 2 letters). This is a valid historical Dutch license plate format."

## Bug Summary

The license plate validation system currently only accepts modern Dutch license plate formats (Sidecode 1-9) but incorrectly rejects valid historical license plate formats that are still in active use in the Netherlands. This prevents users from registering vehicles with legitimate historical plates.

**Example Failing Input**: K-445-PD (pattern: X-999-XX)  
**Current Behavior**: Validation error - plate rejected  
**Expected Behavior**: Plate accepted and properly formatted  

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Register Vehicle with Historical License Plate (Priority: P1)

A garage employee needs to register a classic car or older vehicle with a historical Dutch license plate format into the GarageOnderhoud system for maintenance tracking.

**Why this priority**: This is a critical bug fix that blocks legitimate business operations. Garages frequently service vintage and classic vehicles with historical plates, and currently cannot register these vehicles in the system.

**Independent Test**: Can be fully tested by attempting to input a historical license plate (e.g., K-445-PD) during vehicle registration and verifying it is accepted and properly stored.

**Acceptance Scenarios**:

1. **Given** a garage employee is registering a vehicle, **When** they enter the historical license plate "K-445-PD", **Then** the system accepts it without validation errors
2. **Given** a garage employee is registering a vehicle, **When** they enter the historical license plate "AB-12-CD", **Then** the system accepts it and formats it correctly with proper hyphen placement
3. **Given** multiple historical plate formats are used, **When** plates like "K-445-PD" (X-999-XX), "AB-12-CD" (XX-99-XX), or "A-123-BC" (X-999-XX) are entered, **Then** all are accepted as valid

---

### User Story 2 - View and Search Historical Plates (Priority: P2)

A garage employee needs to search for and view vehicles registered with historical license plates to access their maintenance records.

**Why this priority**: Once historical plates can be registered, users need to retrieve those records. This ensures the system is fully functional for historical plates, not just accepting them.

**Independent Test**: Can be tested by registering vehicles with historical plates and then searching/filtering by those plate numbers to verify they are stored and retrievable.

**Acceptance Scenarios**:

1. **Given** a vehicle with historical plate "K-445-PD" is registered, **When** the employee searches for "K-445-PD", **Then** the vehicle record is found and displayed
2. **Given** multiple vehicles with different plate formats exist, **When** the employee filters or sorts by license plate, **Then** historical plates are included in results alongside modern plates
3. **Given** a historical plate is displayed in the system, **When** the employee views the vehicle details, **Then** the plate is shown with proper formatting (e.g., "K-445-PD" not "K445PD")

---

### User Story 3 - Batch Import with Mixed Plate Formats (Priority: P3)

A garage needs to import existing vehicle records from legacy systems that include both modern and historical license plate formats.

**Why this priority**: While less critical than individual registration, this enables smooth data migration and prevents errors during bulk operations.

**Independent Test**: Can be tested by preparing a data import file with mixed plate formats and verifying all records are successfully imported.

**Acceptance Scenarios**:

1. **Given** a batch import file contains both modern plates (e.g., "XX-999-XX") and historical plates (e.g., "K-445-PD"), **When** the import is executed, **Then** all valid plates are accepted without errors
2. **Given** an import contains 100 vehicles with various plate formats, **When** processing completes, **Then** all valid historical and modern plates are imported successfully

---

### Edge Cases

- What happens when a historical plate format has inconsistent spacing or missing hyphens (e.g., "K445PD" instead of "K-445-PD")?
- How does the system handle plates that match historical patterns but with invalid characters (e.g., "K-AAA-PD" where numbers are expected)?
- What happens when a plate could match multiple historical patterns (overlap between formats)?
- How does the system distinguish between genuinely invalid plates and valid historical formats not yet in the system?
- What happens when historical plates are entered in lowercase (e.g., "k-445-pd")?

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: System MUST accept all valid historical Dutch license plate formats in addition to modern Sidecode formats
- **FR-002**: System MUST validate historical license plates against their specific pattern rules (e.g., X-999-XX must have exactly 1 letter, 3 digits, 2 letters)
- **FR-003**: System MUST properly format historical license plates with correct hyphen placement regardless of input format
- **FR-004**: System MUST treat historical and modern license plates equivalently in all search, filter, and display operations
- **FR-005**: System MUST normalize input by removing extra spaces and converting to uppercase before validation
- **FR-006**: System MUST provide clear, specific error messages that distinguish between invalid formats and valid historical formats
- **FR-007**: System MUST support at minimum the following historical patterns:
  - XX-99-99 (2 letters, 2 numbers, 2 numbers)
  - 99-99-XX (2 numbers, 2 numbers, 2 letters)
  - 99-XX-99 (2 numbers, 2 letters, 2 numbers)
  - XX-99-XX (2 letters, 2 numbers, 2 letters)
  - XX-XX-99 (2 letters, 2 letters, 2 numbers)
  - X-999-XX (1 letter, 3 numbers, 2 letters) - the failing example
  - 9-XXX-99 (1 number, 3 letters, 2 numbers)

### Key Entities

- **License Plate**: A unique vehicle identifier following either modern (Sidecode 1-9) or historical Dutch formatting rules, consisting of letters (X) and numbers (9) separated by hyphens in specific patterns

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: All documented historical Dutch license plate patterns are accepted by the validation system without errors
- **SC-002**: The specific test case "K-445-PD" is successfully validated and stored in the system
- **SC-003**: Existing vehicles with modern plates continue to function without regression
- **SC-004**: Historical plates are formatted consistently with proper hyphen placement in all system displays
- **SC-005**: Validation error messages accurately identify the specific issue (format mismatch, invalid characters, etc.) for both historical and modern plates

## Assumptions

- Historical Dutch license plates follow documented RDW (Netherlands Vehicle Authority) patterns
- The X-999-XX pattern is one of several valid historical formats that need to be supported
- Historical plates use the same character set as modern plates (uppercase letters A-Z excluding vowels in certain positions, digits 0-9)
- The existing validation logic for modern plates is working correctly and should not be modified
- Historical plates should be formatted with hyphens in the same positions as they appear in official documentation

## Dependencies

- Requires access to complete documentation of historical Dutch license plate formats
- May need to verify patterns with RDW or official Dutch vehicle registration database
- Depends on existing license plate validation infrastructure in feature 002-dutch-plate-formatting

## Scope

**In Scope**:
- Adding validation rules for historical Dutch license plate formats
- Updating formatting logic to handle historical patterns
- Ensuring historical plates work in registration, search, and display
- Providing clear error messages for invalid historical plates

**Out of Scope**:
- Validation of foreign (non-Dutch) license plates
- Special handling for diplomatic, military, or temporary plates unless they follow standard historical patterns
- Historical plates from before 1951 (if different formatting rules apply)
- Integration with external RDW validation services
- Changing the validation logic for existing modern Sidecode patterns
