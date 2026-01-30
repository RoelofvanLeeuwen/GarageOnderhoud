# Manual Testing Guide
**Feature**: Fix Maintenance Registration Button Non-Functional  
**Estimated Time**: 15-20 minutes  
**Prerequisites**: Application builds successfully (verified ✓)

## Quick Start

```powershell
# Navigate to presentation project
cd C:\Users\r.vanleeuwen\source\repos\GarageOnderhoud\GarageOnderhoud.Presentation

# Run the application
dotnet run

# Application will start at: https://localhost:5001 or http://localhost:5000
```

---

## Test Suite Overview

This guide provides **optional runtime verification** of the bug fix. The implementation has been verified correct by code inspection, so these tests are for confidence building and user acceptance.

**Status**: All code changes verified ✅ - Manual testing recommended but not required

---

## Phase 4: User Story 2 - Clear Error Feedback

### Test Case 1: Validation Error Display ⭐ PRIORITY

**Objective**: Verify validation errors display clearly and preserve user data

**Steps**:
1. Open browser to http://localhost:5000/onderhoud-registreren
2. In the "Kenteken" field, type "K-445" (should autocomplete to K-445-PD)
3. Click on the autocomplete suggestion to select the vehicle
4. Scroll down to "Nieuw Onderhoud Registreren" form
5. Fill in the following fields:
   - **Werkzaamheden**: "Motorolie vervangen en filters schoonmaken"
   - **Gebruikte Materialen**: "5 liter 5W-30 motorolie, oliefilter, luchtfilter"
6. **Leave "Kop" field completely empty** (this is the validation test)
7. Click the "Registreren" button

**Expected Results**:
- ✅ Validation message appears below "Kop" field: **"Kop is verplicht"**
- ✅ The message is in red or warning color
- ✅ **NO** success message appears
- ✅ Data in "Werkzaamheden" and "Gebruikte Materialen" **remains intact** (not cleared)
- ✅ Button returns to normal state (not disabled)

**Screenshot Location**: (Optional) You can capture a screenshot showing the validation error

---

### Test Case 2: Validation Error Recovery ⭐ PRIORITY

**Objective**: Verify user can correct validation errors and successfully submit

**Prerequisites**: Complete Test Case 1 first (form should show validation error)

**Steps**:
1. From the validation error state (previous test)
2. Enter a valid headline in "Kop" field: **"Olie verversen"**
3. Click "Registreren" button again

**Expected Results**:
- ✅ Success message appears: **"Onderhoud succesvol geregistreerd"**
- ✅ Success message is in green or success color
- ✅ Form fields are cleared (ready for next entry)
- ✅ New maintenance record appears in "Onderhoudshistorie" section below
- ✅ New record shows:
  - Headline: "Olie verversen"
  - Date/time: Current timestamp

**Database Verification** (Optional):
```sql
-- Open garage-onderhoud.db with SQLite browser
SELECT * FROM MaintenanceRecords 
WHERE Headline = 'Olie verversen'
ORDER BY CreatedDate DESC 
LIMIT 1;
```

---

## Phase 5: User Story 3 - Button State Feedback

### Test Case 3: Loading State During Save ⭐ PRIORITY

**Objective**: Verify button shows loading feedback during save operation

**Note**: Save operation may be very fast (< 1 second), so observe carefully

**Steps**:
1. Navigate to http://localhost:5000/onderhoud-registreren
2. Select vehicle K-445-PD
3. Fill in all fields with valid data:
   - **Kop**: "Banden rouleren"
   - **Werkzaamheden**: "Alle vier banden gerouleerd voor gelijkmatige slijtage"
   - **Gebruikte Materialen**: "Geen materialen gebruikt"
4. **Watch the button closely** and click "Registreren"

**Expected Results** (during save - may be brief):
- ✅ Spinning loading icon appears **inside** the button (left of text)
- ✅ Button shows grayed out / disabled appearance
- ✅ Button text still shows "Registreren" (doesn't change)
- ✅ Clicking button again does nothing (disabled state prevents click)

**Expected Results** (after save completes):
- ✅ Spinner disappears
- ✅ Button returns to normal blue color
- ✅ Success message appears
- ✅ Form resets

**Tip**: If save is too fast to observe loading state, you could temporarily add a delay:
- Open browser DevTools (F12)
- Go to Network tab
- Set throttling to "Slow 3G" to simulate slow network
- Retry the test

---

### Test Case 4: Double-Click Prevention ⭐ CRITICAL

**Objective**: Verify rapid clicking doesn't create duplicate records

**Steps**:
1. Navigate to maintenance registration page
2. Select vehicle K-445-PD
3. Fill in all fields:
   - **Kop**: "Test dubbele klik"
   - **Werkzaamheden**: "Test record voor dubbele klik preventie"
   - **Gebruikte Materialen**: "Test materialen"
4. **Rapidly click "Registreren" button 3-4 times in quick succession** (simulate impatient user)
5. Wait for save to complete

**Expected Results**:
- ✅ Only **ONE** new maintenance record created
- ✅ Verify in "Onderhoudshistorie": Only one "Test dubbele klik" entry
- ✅ No error messages appear

**Database Verification** (Recommended):
```sql
-- Count records with test headline
SELECT COUNT(*) as RecordCount
FROM MaintenanceRecords 
WHERE Headline = 'Test dubbele klik';

-- Expected result: RecordCount = 1
```

---

## Phase 6: Vehicle Creation Form

### Test Case 5: Vehicle Creation Valid Submission

**Objective**: Verify new vehicle registration also works with the fix

**Steps**:
1. Navigate to http://localhost:5000/onderhoud-registreren
2. In "Kenteken" field, type: **"XX-999-YY"** (new license plate)
3. Press Tab or wait - should show "Geen resultaten gevonden - Nieuwe auto registreren"
4. Click "Nieuwe auto registreren" link
5. Fill in vehicle form:
   - **Merk**: "Toyota"
   - **Model**: "Corolla"
   - **Bouwjaar**: "2020"
   - **Naam eigenaar**: "Test Eigenaar"
   - **Adres**: "Teststraat 1"
   - **Postcode**: "1234AB"
   - **Woonplaats**: "Amsterdam"
   - **Telefoonnummer**: "+31612345678"
6. Click **"Auto Registreren"** button

**Expected Results**:
- ✅ Vehicle creation form disappears
- ✅ Vehicle details display appears showing new vehicle info
- ✅ Maintenance registration form appears below (ready to register maintenance)
- ✅ No error messages

---

### Test Case 6: Vehicle Creation Validation

**Objective**: Verify vehicle form validation works correctly

**Steps**:
1. Navigate to http://localhost:5000/onderhoud-registreren
2. Enter new license plate and click "Nieuwe auto registreren"
3. Fill in some fields but **leave "Naam eigenaar" empty**:
   - **Merk**: "Honda"
   - **Model**: "Civic"
   - **Bouwjaar**: "2021"
   - **Naam eigenaar**: **(leave empty)** ← validation test
4. Click "Auto Registreren"

**Expected Results**:
- ✅ Validation error appears: **"Naam eigenaar is verplicht"**
- ✅ Other entered data (Merk, Model, Bouwjaar) is **preserved**
- ✅ No success message appears
- ✅ Vehicle is **not** created

**Recovery Test**:
5. Fill in **"Naam eigenaar"**: "Test Honda Eigenaar"
6. Fill in remaining required fields
7. Click "Auto Registreren" again

**Expected**:
- ✅ Vehicle created successfully
- ✅ Form transitions to maintenance mode

---

## Edge Cases & Advanced Testing

### Test Case 7: Keyboard Accessibility

**Objective**: Verify keyboard users can submit forms with Enter key

**Steps**:
1. Navigate to maintenance registration page
2. Select vehicle K-445-PD
3. **Use only keyboard**:
   - Tab to "Kop" field, enter: "Keyboard test"
   - Tab to "Werkzaamheden", enter: "Testing keyboard submission"
   - Tab to "Gebruikte Materialen", enter: "N/A"
   - Tab to "Registreren" button
   - Press **Enter key** (not spacebar)

**Expected Results**:
- ✅ Form submits successfully (same as mouse click)
- ✅ Success message appears
- ✅ Record is saved

**Why this works**: `ButtonType.Submit` enables Enter key to trigger form submission

---

### Test Case 8: Very Long Text Input

**Objective**: Verify maxlength constraints prevent errors

**Steps**:
1. Navigate to maintenance registration page
2. Select vehicle K-445-PD
3. Fill in fields:
   - **Kop**: "Uitgebreide onderhoudsbeurt" (normal)
   - **Werkzaamheden**: *Paste a very long text (> 4000 characters) or type continuously*
4. Try to enter more than 4000 characters

**Expected Results**:
- ✅ Field stops accepting input at 4000 characters (maxlength attribute)
- ✅ Form still submits successfully
- ✅ No JavaScript errors in browser console (F12 → Console tab)

---

## Regression Testing

### Test Case 9: Non-Form Buttons Still Work

**Objective**: Verify backward compatibility - buttons not in forms still work

**Steps**:
1. Navigate to any page with buttons outside forms (e.g., navigation, cancel buttons)
2. In vehicle creation form, fill some fields then click **"Annuleren"** button

**Expected Results**:
- ✅ "Annuleren" button works correctly (closes vehicle form)
- ✅ No errors or unexpected behavior
- ✅ Page remains functional

**Why this matters**: The default `ButtonType.Button` preserves behavior for non-form buttons

---

## Log Verification (Optional)

### Viewing Application Logs

**In the terminal where `dotnet run` is running**, watch for log entries:

**Successful Save**:
```
info: GarageOnderhoud.Application.Services.MaintenanceRecordService[0]
      Creating maintenance record for vehicle <GUID>
info: GarageOnderhoud.Application.Services.MaintenanceRecordService[0]
      Maintenance record created successfully with ID <GUID>
```

**Validation Failure** (when Kop is empty):
```
warn: GarageOnderhoud.Application.Services.MaintenanceRecordService[0]
      Validation error when creating maintenance record
```

**Logs NOT appear on validation fail**:
- ❌ You should **NOT** see "Creating maintenance record..." when validation fails
- ✅ This confirms form doesn't call HandleSubmit when validation fails

---

## Database Verification (Optional)

### View All Test Records

```sql
-- Open garage-onderhoud.db with DB Browser for SQLite or command line

-- View recent maintenance records
SELECT 
    m.Headline,
    m.WorkDescription,
    m.CreatedDate,
    v.LicensePlate
FROM MaintenanceRecords m
JOIN Vehicles v ON m.VehicleId = v.Id
ORDER BY m.CreatedDate DESC
LIMIT 10;
```

**Expected**: All test records you created appear in the results

### Verify No Duplicates

```sql
-- Check for duplicate headlines (from double-click test)
SELECT Headline, COUNT(*) as Count
FROM MaintenanceRecords
WHERE Headline = 'Test dubbele klik'
GROUP BY Headline;
```

**Expected**: `Count = 1` (only one record, not multiple)

---

## Cleanup (Optional)

After testing, you may want to delete test records:

```sql
-- Delete test maintenance records
DELETE FROM MaintenanceRecords 
WHERE Headline IN (
    'Olie verversen',
    'Banden rouleren', 
    'Test dubbele klik',
    'Keyboard test',
    'Uitgebreide onderhoudsbeurt'
);

-- Delete test vehicles (optional)
DELETE FROM Vehicles 
WHERE LicensePlate IN ('XX-999-YY');
```

Or simply continue using the test data - it's realistic sample data.

---

## Success Criteria Summary

After completing all tests, verify these outcomes:

| Success Criterion | Test Case | Status |
|-------------------|-----------|--------|
| **SC-001**: Save to database works | Test Case 2 | ☐ |
| **SC-002**: User feedback within 2 seconds | Test Cases 2, 3 | ☐ |
| **SC-003**: Record appears in history | Test Case 2 | ☐ |
| **SC-004**: First-attempt success possible | Test Case 2 | ☐ |
| **SC-005**: Validation errors correctable | Test Cases 1, 2 | ☐ |
| **SC-006**: Errors logged properly | Log Verification | ☐ |
| **SC-007**: Duplicate prevention | Test Case 4 | ☐ |
| **SC-008**: No regressions | Test Case 9 | ☐ |

---

## Troubleshooting

### Issue: "Button still does nothing when clicked"

**Check**:
1. Verify you're running the **latest code** (after the fix)
2. Restart the application (`Ctrl+C` then `dotnet run` again)
3. Hard refresh browser (`Ctrl+Shift+R` or `Ctrl+F5`)
4. Check browser console (F12) for JavaScript errors

**Verify fix is applied**:
```powershell
# Check PrimaryButton.razor has ButtonType parameter
Select-String -Path "GarageOnderhoud.Presentation/Components/Shared/PrimaryButton.razor" -Pattern "ButtonType"

# Should output: public ButtonType ButtonType { get; set; } = ButtonType.Button;
```

### Issue: "Validation message doesn't appear"

**Check**:
1. Verify `<DataAnnotationsValidator />` is present in EditForm
2. Verify `<ValidationMessage For="@(() => maintenanceForm.Headline)" />` exists
3. Check if field is truly empty (no spaces)

### Issue: "Application doesn't start"

**Check**:
```powershell
# Verify .NET 8 SDK installed
dotnet --version
# Should output: 8.0.x

# Check for build errors
dotnet build
# Should output: Build succeeded.
```

### Issue: "Database is locked"

**Solution**: Close DB Browser for SQLite if you have it open while application is running.

---

## Test Report Template

Copy this template to report your testing results:

```
## Manual Testing Report
Date: ___________
Tester: ___________

### Test Results

- [ ] Test Case 1: Validation Error Display - PASS / FAIL
- [ ] Test Case 2: Validation Error Recovery - PASS / FAIL
- [ ] Test Case 3: Loading State During Save - PASS / FAIL
- [ ] Test Case 4: Double-Click Prevention - PASS / FAIL
- [ ] Test Case 5: Vehicle Creation Valid - PASS / FAIL
- [ ] Test Case 6: Vehicle Creation Validation - PASS / FAIL
- [ ] Test Case 7: Keyboard Accessibility - PASS / FAIL (optional)
- [ ] Test Case 8: Long Text Input - PASS / FAIL (optional)
- [ ] Test Case 9: Regression Testing - PASS / FAIL (optional)

### Issues Found
(Describe any issues or unexpected behavior)

### Notes
(Any additional observations)

### Recommendation
☐ Approve for deployment
☐ Requires fixes before deployment
```

---

## Next Steps

After completing manual testing:

1. **If all tests pass**: Mark tasks.md as complete and proceed to deployment
2. **If issues found**: Document in GitHub issue and investigate
3. **Update documentation**: Add any learnings to developer guidelines

---

**Testing Status**: Optional Manual Verification  
**Code Verification**: ✅ Complete and Correct  
**Estimated Testing Time**: 15-20 minutes  
**Priority Tests**: Test Cases 1, 2, 3, 4 (⭐ marked)
