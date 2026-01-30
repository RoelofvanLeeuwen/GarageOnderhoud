# Component Contract: PrimaryButton

**Component**: `PrimaryButton.razor`  
**Type**: Shared Blazor Component  
**Purpose**: Reusable primary action button with consistent styling

## API Contract

### Parameters

```csharp
/// <summary>
/// The content to display inside the button.
/// </summary>
[Parameter]
public RenderFragment? ChildContent { get; set; }

/// <summary>
/// Event callback triggered when the button is clicked.
/// Only fires if ButtonType is ButtonType.Button. For forms, use OnValidSubmit on EditForm instead.
/// </summary>
[Parameter]
public EventCallback<MouseEventArgs> OnClick { get; set; }

/// <summary>
/// Determines whether the button is disabled.
/// </summary>
[Parameter]
public bool Disabled { get; set; } = false;

/// <summary>
/// Additional CSS classes to apply to the button.
/// </summary>
[Parameter]
public string? Class { get; set; }

/// <summary>
/// Specifies the button type. Use ButtonType.Submit for form submission buttons.
/// Defaults to ButtonType.Button for backward compatibility.
/// </summary>
[Parameter]
public ButtonType ButtonType { get; set; } = ButtonType.Button;
```

### Rendering Contract

**Output**: Renders a `MudButton` component with:
- `Variant.Filled` (filled background)
- `Color.Primary` (theme primary color)
- `ButtonType` passed through to MudButton
- Custom CSS class `"primary-button"` plus any additional classes from `Class` parameter

### Usage Examples

#### Example 1: Form Submit Button

```razor
<EditForm Model="@model" OnValidSubmit="HandleSubmit">
    <DataAnnotationsValidator />
    
    <InputText @bind-Value="model.Name" />
    <ValidationMessage For="@(() => model.Name)" />
    
    <PrimaryButton ButtonType="ButtonType.Submit" Disabled="@isSubmitting">
        @if (isSubmitting)
        {
            <span class="spinner-border spinner-border-sm me-2"></span>
        }
        Submit
    </PrimaryButton>
</EditForm>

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

**Behavior**:
- Clicking button triggers form validation
- If valid: `OnValidSubmit` fires, `HandleSubmit()` executes
- If invalid: Validation messages display, no submission
- Button disabled during submission (prevents double-click)

#### Example 2: Action Button (Non-Form)

```razor
<PrimaryButton OnClick="@HandleAction" Disabled="@isProcessing">
    @if (isProcessing)
    {
        <span class="spinner-border spinner-border-sm me-2"></span>
    }
    Perform Action
</PrimaryButton>

@code {
    private bool isProcessing = false;
    
    private async Task HandleAction()
    {
        isProcessing = true;
        try 
        {
            // Action logic
        }
        finally 
        {
            isProcessing = false;
        }
    }
}
```

**Behavior**:
- Clicking button fires `OnClick` event immediately
- No form validation
- Button disabled during processing

## Behavior Specification

### ButtonType Behavior Matrix

| ButtonType | Inside EditForm | Click Behavior | Validation Triggered | OnClick Fired |
|-----------|-----------------|----------------|---------------------|---------------|
| `Button` (default) | No | Immediate action | No | Yes |
| `Button` | Yes | OnClick fires, no form submission | No | Yes |
| `Submit` | No | OnClick fires (no form to submit) | No | Yes* |
| `Submit` | Yes | Form validation + submission | Yes | No** |
| `Reset` | Yes | Form fields reset to initial values | No | No |

\* If OnClick is specified  
\** EditForm's OnValidSubmit or OnSubmit fires instead

### Disabled State

When `Disabled="true"`:
- Button appears visually disabled (grayed out)
- Click events do not fire
- Form submission does not occur (even if ButtonType.Submit)
- Keyboard navigation skips the button

## Breaking Changes from Previous Version

### Change: Added ButtonType Parameter

**Before** (bug - form submission did not work):
```razor
<EditForm Model="@model" OnValidSubmit="HandleSubmit">
    <PrimaryButton>Submit</PrimaryButton>  <!-- Did not trigger form submission -->
</EditForm>
```

**After** (fixed):
```razor
<EditForm Model="@model" OnValidSubmit="HandleSubmit">
    <PrimaryButton ButtonType="ButtonType.Submit">Submit</PrimaryButton>
</EditForm>
```

**Backward Compatibility**:
- Default value `ButtonType.Button` maintains existing behavior for non-form buttons
- Forms that were broken will now require explicit `ButtonType.Submit`
- Non-form buttons continue to work without changes

## Accessibility

### Keyboard Accessibility

- **Tab**: Button is focusable via Tab key
- **Enter/Space**: Activates button when focused
- **Disabled state**: Button removed from tab order

### Screen Reader Accessibility

- Button text should be descriptive
- Loading spinners should have `role="status"` and `aria-hidden="true"`
- Validation errors announced by `ValidationMessage` components

## Testing Checklist

- [ ] Verify button renders with correct MudBlazor variant and color
- [ ] Test form submission with `ButtonType.Submit`
- [ ] Test validation errors display correctly
- [ ] Test disabled state prevents clicks
- [ ] Test keyboard accessibility (Tab, Enter, Space)

## Dependencies

- **MudBlazor**: `MudButton` component
- **MudBlazor.ButtonType**: Enum for button types
