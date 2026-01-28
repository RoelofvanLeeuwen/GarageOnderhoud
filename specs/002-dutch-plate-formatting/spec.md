# Feature Specification: Dutch License Plate Formatting

**Feature Branch**: `002-dutch-plate-formatting`  
**Created**: 2025-01-16  
**Status**: Draft  
**Input**: User description: "Dutch license plates should always be displayed in the correct Dutch format on screen. This formatting applies to all presentations: forms, overview screens, lists, etc. Users can input license plates with or without dashes (flexible input). The system must store and work internally without dashes (normalized storage). Only apply this formatting for Dutch license plates."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - View Formatted License Plates (Priority: P1)

As a garage employee, when I view vehicle information anywhere in the system (customer lists, maintenance records, search results), I need to see Dutch license plates in the standard Dutch format so that I can quickly and accurately identify vehicles according to familiar Dutch conventions.

**Why this priority**: This is the core value of the feature - ensuring all Dutch license plates are consistently displayed in a readable, recognizable format throughout the application. Without this, the feature provides no value to users.

**Independent Test**: Can be fully tested by displaying existing vehicle records with Dutch license plates and verifying they appear in proper Dutch format (e.g., "12-AB-34" or "AB-123-C") in all screen locations.

**Acceptance Scenarios**:

1. **Given** a vehicle with Dutch license plate "12AB34" exists in the system, **When** I view the vehicle details screen, **Then** the license plate displays as "12-AB-34"
2. **Given** multiple vehicles with Dutch license plates exist, **When** I view a customer's vehicle list, **Then** all Dutch license plates display in proper Dutch format with correct dash placement
3. **Given** I am viewing a maintenance history report, **When** the report contains Dutch license plates, **Then** each license plate displays in the standard Dutch format
4. **Given** a vehicle with Dutch license plate "ABCD12" exists, **When** I view this vehicle anywhere in the system, **Then** the license plate displays as "AB-CD-12"

---

### User Story 2 - Flexible License Plate Input (Priority: P2)

As a garage employee entering vehicle information, I need to be able to type license plates with or without dashes so that I can enter data quickly without worrying about exact formatting during data entry.

**Why this priority**: This improves user efficiency during data entry by accepting any reasonable input format. It's secondary to display formatting but critical for user acceptance and productivity.

**Independent Test**: Can be fully tested by creating/editing vehicle records with various license plate formats (with dashes, without dashes, mixed case) and verifying the system accepts all formats and stores them correctly.

**Acceptance Scenarios**:

1. **Given** I am creating a new vehicle record, **When** I enter license plate "12AB34" (no dashes), **Then** the system accepts the input without errors
2. **Given** I am creating a new vehicle record, **When** I enter license plate "12-AB-34" (with dashes), **Then** the system accepts the input without errors
3. **Given** I enter a license plate in mixed case like "ab-12-cd", **When** I save the record, **Then** the system accepts it and normalizes the format
4. **Given** I enter a license plate with extra spaces like "12 AB 34", **When** I save the record, **Then** the system accepts it and normalizes the format

---

### User Story 3 - Consistent Internal Storage (Priority: P3)

As a system administrator, I need all Dutch license plates stored without dashes in a normalized format so that searches, database queries, and data integrations work reliably without format ambiguity.

**Why this priority**: This ensures data consistency and reliable searching/filtering. It's important for system integrity but doesn't directly affect daily user interactions, making it P3.

**Independent Test**: Can be fully tested by entering various formatted license plates, then inspecting the database or performing exact-match searches to verify normalized storage (no dashes, uppercase).

**Acceptance Scenarios**:

1. **Given** I enter license plate "12-AB-34", **When** the system stores it, **Then** it is saved as "12AB34" (no dashes, uppercase)
2. **Given** I search for a vehicle using prefix "12AB", **When** the search executes, **Then** it finds all vehicles with license plates starting with "12AB" (e.g., "12AB34", "12AB56")
3. **Given** I search for "12-ab" (with dashes, lowercase), **When** the search executes, **Then** it normalizes the input and finds vehicles with plates starting with "12AB" (case-insensitive)
4. **Given** multiple vehicles exist with license plates entered in different formats, **When** I query the database, **Then** all license plates are stored in the same normalized format (uppercase, no dashes)

---

### Edge Cases

- License plates with lowercase letters during input are normalized to uppercase before validation and storage
- License plates with extra spaces or dashes are normalized (spaces/dashes removed) before validation
- Invalid formats that don't match any known Dutch pattern (e.g., "ABC123DEF" - 9 characters, or only numbers "123456", or only letters "ABCDEF") are rejected with a validation error requiring user correction
- During data import/migration, invalid license plates must be flagged in an error report for manual review and correction
- Very old Dutch license plate formats that don't match current standard patterns are treated as invalid and require validation override or manual handling
- Non-Dutch license plates (identified by country code or explicitly marked) bypass Dutch validation rules entirely, are stored with minimal normalization (uppercase, trimmed spaces only), and displayed as-is without Dutch dash formatting
- Special characters beyond dashes and spaces (e.g., dots, slashes) in license plate input are rejected as invalid format for Dutch plates

## Clarifications

### Session 2026-01-28

- Q: How should the system handle invalid license plate formats that don't match any known Dutch pattern? → A: Show validation error and require correction before saving (strict)
- Q: What level of detail should validation error messages provide to users? → A: Pattern-specific guidance (e.g., "Invalid format. Dutch plates must match XX-99-99, 99-XX-99, etc.")
- Q: Search behavior for partial matches → A: Prefix matching only (e.g., "12AB" finds "12AB34")
- Q: Case sensitivity in search → A: Case-insensitive search
- Q: Non-Dutch license plate handling → A: Store as-is with minimal normalization (uppercase, trim spaces) but no Dutch formatting

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: System MUST display all Dutch license plates in the correct Dutch format pattern with appropriate dash placement based on the recognized pattern (e.g., "12-AB-34", "AB-123-C", "1-ABC-23")
- **FR-002**: System MUST apply Dutch license plate formatting to all UI presentations including forms, tables, lists, search results, reports, and detail screens
- **FR-003**: System MUST accept license plate input with or without dashes during data entry
- **FR-004**: System MUST accept license plate input in any case (uppercase, lowercase, mixed) during data entry
- **FR-005**: System MUST store all Dutch license plates internally without dashes in uppercase normalized format (e.g., "12AB34")
- **FR-006**: System MUST recognize standard Dutch license plate patterns to determine correct dash placement for display
- **FR-007**: System MUST normalize license plate input by removing dashes and spaces, and converting to uppercase before storage
- **FR-008**: System MUST allow searching for vehicles by license plate using case-insensitive prefix matching (e.g., searching "12ab" or "12AB" will both find plates starting with "12AB" like "12AB34")
- **FR-009**: System MUST only apply Dutch formatting rules to license plates identified as Dutch format
- **FR-010**: System MUST validate license plate input against known Dutch patterns and reject invalid formats with a clear validation error message
- **FR-011**: System MUST prevent saving of vehicle records with invalid Dutch license plate formats (strict validation)
- **FR-012**: System MUST provide pattern-specific validation error messages that guide users to correct formats (e.g., "Invalid format. Dutch plates must match one of: XX-99-99, 99-99-XX, 99-XX-99, XX-99-XX, XX-XX-99, 99-XX-XX (X=letter, 9=digit)")
- **FR-013**: System MUST store non-Dutch license plates with minimal normalization only (uppercase conversion and space trimming), preserving original character sequence without applying Dutch dash formatting

### Key Entities

- **License Plate**: Represents a vehicle's registration identifier. Key attributes include the raw plate value (stored normalized: uppercase, no dashes for Dutch plates; uppercase with trimmed spaces for non-Dutch plates), country/region identifier (to determine if Dutch formatting applies), and the formatted display value (computed based on pattern recognition for Dutch plates, displayed as-is for non-Dutch plates). The license plate is associated with a vehicle entity and is used throughout the system for vehicle identification and search.

## Dependencies and Assumptions

### Assumptions

- **A-001**: Dutch license plates follow standard RDW (Netherlands Vehicle Authority) patterns with 6 characters total (combinations of 2-4 digits and 2-4 letters)
- **A-002**: The most common modern Dutch license plate patterns are: XX-99-99, 99-99-XX, 99-XX-99, XX-99-XX, XX-XX-99, 99-XX-XX (where X = letter, 9 = digit)
- **A-003**: The GarageOnderhoud application primarily serves Dutch customers with Dutch-registered vehicles
- **A-004**: Users are familiar with standard Dutch license plate format and expect to see dashes in the display
- **A-005**: License plates are stored as text/string data type in the system
- **A-006**: The system already has a concept of vehicle/license plate entities that can be enhanced

### Dependencies

- **D-001**: Requires access to vehicle/license plate data storage for reading and writing
- **D-002**: Depends on all UI screens that display license plates being updated to use the new formatting logic
- **D-003**: Search functionality must be updated to handle normalized license plate matching

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 100% of Dutch license plates display in correct Dutch format across all screens (forms, lists, tables, reports)
- **SC-002**: Users can successfully enter license plates in any reasonable format (with dashes, without dashes, any case) with 100% acceptance rate
- **SC-003**: Vehicle searches by license plate return correct results regardless of input format (with/without dashes, any case) with 100% accuracy
- **SC-004**: Data entry time for license plates is not increased compared to current process (target: under 5 seconds per plate)
- **SC-005**: Zero data inconsistencies in license plate storage format after feature deployment (all stored as normalized uppercase without dashes)
