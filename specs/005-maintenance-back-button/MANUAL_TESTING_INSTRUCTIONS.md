# Manual Testing Instructions

## Quick Start

To test the back button feature:

```bash
cd C:\Users\r.vanleeuwen\source\repos\GarageOnderhoud\GarageOnderhoud.Presentation
dotnet run
```

Then navigate to: **https://localhost:5001/onderhoud-registreren**

## Test Checklist

Execute these 5 critical tests:

### ✅ T013: Button Appears After Vehicle Selection
1. Enter a license plate (e.g., "AB-12-CD")
2. Select a vehicle from autocomplete
3. **VERIFY**: "Terug naar zoeken" button appears below vehicle details
4. **VERIFY**: Button has left arrow icon

### ✅ T014: Button Returns to Search Screen
1. With vehicle selected, click "Terug naar zoeken"
2. **VERIFY**: Page shows license plate search input
3. **VERIFY**: Input is empty
4. **VERIFY**: Vehicle details hidden
5. **VERIFY**: No messages displayed

### ✅ T015: Form Data Cleared
1. Select a vehicle
2. Fill in maintenance form fields:
   - Kop: "Test"
   - Werkzaamheden: "Description"
3. Click "Terug naar zoeken"
4. Select same vehicle again
5. **VERIFY**: All form fields are empty

### ✅ T016: Button NOT Visible Initially
1. Go to onderhoud-registreren page
2. **VERIFY**: "Terug naar zoeken" button is NOT visible
3. **VERIFY**: Only license plate search is shown

### ✅ T017: Escape Key Works
1. Select a vehicle
2. Press **Escape** key
3. **VERIFY**: Same result as clicking button
4. Go to initial screen (no vehicle)
5. Press Escape
6. **VERIFY**: No effect

## Mark Tests Complete

After testing, update tasks.md:

```markdown
- [X] T013 Test Scenario 1 - ✅ PASS
- [X] T014 Test Scenario 2 - ✅ PASS
- [X] T015 Test Scenario 3 - ✅ PASS
- [X] T016 Test Scenario 4 - ✅ PASS
- [X] T017 Test keyboard accessibility - ✅ PASS
```

## If All Tests Pass

Continue to Phase 3-7 or commit the feature:

```bash
git add .
git commit -m "feat: Add Terug button to maintenance registration page"
git push origin 005-maintenance-back-button
```

## If Tests Fail

Document failures in IMPLEMENTATION_COMPLETE.md and debug issues.
