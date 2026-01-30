# Developer Guidelines: Button Usage in Forms

**Last Updated**: 2025-01-30  
**Related Fix**: Maintenance Registration Button Bug (#004)

## Overview

This document provides guidelines for using `PrimaryButton` and `SecondaryButton` components within Blazor `EditForm` components to ensure proper form submission and validation behavior.

## Problem Background

**Root Cause**: Buttons inside `EditForm` must have `type="submit"` to trigger form validation and the `OnValidSubmit` event. By default, MudBlazor `MudButton` components use `type="button"`, which does not submit forms.

**Solution**: Both `PrimaryButton` and `SecondaryButton` components now support a `ButtonType` parameter that can be set to `ButtonType.Submit` for form submission buttons.

## Guidelines

### 1. Form Submission Buttons - ALWAYS Use ButtonType.Submit

When using `PrimaryButton` or `SecondaryButton` inside an `EditForm` where the button should trigger form submission:

✅ **CORRECT**:
```razor
<EditForm Model="@model" OnValidSubmit="HandleSubmit">
    <DataAnnotationsValidator />
    
    <InputText @bind-Value="model.Name" />
    <ValidationMessage For="@(() => model.Name)" />
    
    <PrimaryButton ButtonType="ButtonType.Submit" Disabled="@isSubmitting">
        Submit
    </PrimaryButton>
</EditForm>
```

❌ **INCORRECT** (Button will not submit the form):
```razor
<EditForm Model="@model" OnValidSubmit="HandleSubmit">
    <PrimaryButton Disabled="@isSubmitting">
        Submit
    </PrimaryButton>
</EditForm>
```

### 2. Action Buttons (Non-Form) - Omit ButtonType or Use ButtonType.Button

For buttons that perform actions outside of form submission (navigation, dialogs, etc.):

✅ **CORRECT** (default is ButtonType.Button):
```razor
<PrimaryButton OnClick="@NavigateToHome">
    Go Home
</PrimaryButton>
```

✅ **ALSO CORRECT** (explicit):
```razor
<PrimaryButton ButtonType="ButtonType.Button" OnClick="@OpenDialog">
    Open Dialog
</PrimaryButton>
```

### 3. Cancel/Secondary Buttons in Forms

Cancel or secondary action buttons in forms should typically use `ButtonType.Button` (the default) to avoid triggering form submission:

✅ **CORRECT**:
```razor
<EditForm Model="@model" OnValidSubmit="HandleSubmit">
    <!-- Form fields -->
    
    <PrimaryButton ButtonType="ButtonType.Submit">Save</PrimaryButton>
    <SecondaryButton OnClick="@Cancel">Cancel</SecondaryButton>  <!-- Default is ButtonType.Button -->
</EditForm>
```

### 4. Loading States and Disabled Buttons

Always disable submit buttons during form submission to prevent duplicate submissions:

✅ **CORRECT**:
```razor
<PrimaryButton ButtonType="ButtonType.Submit" Disabled="@isSubmitting">
    @if (isSubmitting)
    {
        <span class="spinner-border spinner-border-sm me-2" role="status" aria-hidden="true"></span>
    }
    Save
</PrimaryButton>

@code {
    private bool isSubmitting = false;
    
    private async Task HandleSubmit()
    {
        isSubmitting = true;
        try 
        {
            // Save logic
        }
        finally 
        {
            isSubmitting = false;
        }
    }
}
```

## Common Patterns

### Pattern 1: Simple Form Submit
```razor
<EditForm Model="@model" OnValidSubmit="HandleSubmit">
    <DataAnnotationsValidator />
    <ValidationSummary />
    
    <!-- Form inputs -->
    
    <PrimaryButton ButtonType="ButtonType.Submit">Submit</PrimaryButton>
</EditForm>
```

### Pattern 2: Form with Submit and Cancel
```razor
<EditForm Model="@model" OnValidSubmit="HandleSubmit">
    <DataAnnotationsValidator />
    
    <!-- Form inputs -->
    
    <div class="button-group">
        <PrimaryButton ButtonType="ButtonType.Submit" Disabled="@isSubmitting">
            Save
        </PrimaryButton>
        <SecondaryButton OnClick="@Cancel">
            Cancel
        </SecondaryButton>
    </div>
</EditForm>
```

### Pattern 3: Form with Loading State
```razor
<EditForm Model="@model" OnValidSubmit="HandleSubmit">
    <DataAnnotationsValidator />
    
    <!-- Form inputs -->
    
    <PrimaryButton ButtonType="ButtonType.Submit" Disabled="@isSubmitting">
        @if (isSubmitting)
        {
            <span class="spinner-border spinner-border-sm me-2"></span>
        }
        @(isSubmitting ? "Saving..." : "Save")
    </PrimaryButton>
</EditForm>
```

## Validation Behavior

### Expected Flow with ButtonType.Submit

1. User clicks submit button
2. Blazor triggers form validation (via `DataAnnotationsValidator`)
3. **If valid**: `OnValidSubmit` event fires → Handler method executes
4. **If invalid**: Validation messages display, submission blocked

### What Happens Without ButtonType.Submit

1. User clicks button
2. **NOTHING HAPPENS** - No validation, no submission
3. Silent failure - no user feedback

## Troubleshooting

### Issue: Button does nothing when clicked

**Possible Causes**:
- Missing `ButtonType="ButtonType.Submit"` parameter
- Using `OnSubmit` instead of `OnValidSubmit` (bypasses validation)
- Button outside `EditForm` tags

**Solution**:
```razor
<!-- Verify this pattern -->
<EditForm Model="@model" OnValidSubmit="HandleSubmit">
    <PrimaryButton ButtonType="ButtonType.Submit">Submit</PrimaryButton>
</EditForm>
```

### Issue: Form submits even with validation errors

**Possible Cause**: Using `OnSubmit` instead of `OnValidSubmit`

**Solution**: Change to `OnValidSubmit`:
```razor
<EditForm Model="@model" OnValidSubmit="HandleSubmit">  <!-- Not OnSubmit -->
    <DataAnnotationsValidator />
    <!-- ... -->
</EditForm>
```

### Issue: Multiple records created from single click

**Possible Cause**: Button not disabled during submission

**Solution**: Add disabled state:
```razor
<PrimaryButton ButtonType="ButtonType.Submit" Disabled="@isSubmitting">
    Submit
</PrimaryButton>
```

## Code Review Checklist

When reviewing code that includes forms:

- [ ] All form submit buttons have `ButtonType="ButtonType.Submit"`
- [ ] All forms use `OnValidSubmit` (not just `OnSubmit`)
- [ ] Submit buttons are disabled during submission (`Disabled="@isSubmitting"`)
- [ ] Cancel/action buttons do NOT have `ButtonType.Submit`
- [ ] Forms include `<DataAnnotationsValidator />` for validation
- [ ] Validation messages displayed with `<ValidationMessage />` or `<ValidationSummary />`

## References

- **Component Contract**: [PrimaryButton-contract.md](contracts/PrimaryButton-contract.md)
- **Implementation Guide**: [quickstart.md](quickstart.md)
- **Root Cause Analysis**: [research.md](research.md)
- [Blazor EditForm Documentation](https://learn.microsoft.com/en-us/aspnet/core/blazor/forms/)
- [MudBlazor MudButton Documentation](https://mudblazor.com/components/button)

## History

- **2025-01-30**: Initial guidelines created following bug fix #004
  - Added `ButtonType` parameter to `PrimaryButton` and `SecondaryButton`
  - Fixed maintenance registration and vehicle creation forms
  - Documented proper usage patterns
