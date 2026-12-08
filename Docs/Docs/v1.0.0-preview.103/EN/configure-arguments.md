# Configure Arguments

The values passed to the parameters of the component in a story are called "arguments". Users can change them at runtime in the "Controls" panel. This page explains which controls the "Controls" panel shows, and how a story can configure them and the initial values of the arguments.

## Built-in Controls

The "Controls" panel chooses a control for each component parameter by the type of the parameter.

| Parameter type | Control in the "Controls" panel |
|---|---|
| `string` | A text area (a color picker with `ControlType.Color`) |
| `bool` | A toggle button |
| `enum` types | A radio button group (a dropdown list with `ControlType.Select`) |
| Numeric types, such as `int` and `double` | A number input |
| `DateOnly` | A date input (year, month, and day) |
| `TimeOnly` | A time input, including seconds |
| `DateTime` | A date and time input, including seconds |
| `DateTimeOffset` | A date and time input, including seconds |
| Arrays and lists, such as `string[]` and `List<int>` | A list of items, with buttons to add and remove an item |
| `RenderFragment` | A text area (see [below](#configure-component-parameters-of-the-renderfragment-type)) |
| Any other type | No control. The panel shows only the current value as text. |

For the nullable forms of `bool`, the numeric types, and the date and time types (such as `int?` and `DateOnly?`), the panel also shows a radio button that sets the value to `null`. When a parameter of these types or an array parameter has no value yet, the panel shows a button such as "Set number" instead of the control. Click it to give the parameter a value.

If none of these controls fits a parameter, you can [provide your own custom parameter controller](#provide-your-own-custom-parameter-controller).

### Date And Time Controls

Starting from v1.0.0-preview.102, the "Controls" panel has controls for the `DateOnly`, `TimeOnly`, `DateTime`, and `DateTimeOffset` types. They use the date and time inputs of the browser.

- The "Set value" button of these types sets the current date and time.
- The input for `DateTimeOffset` has no time zone. So the panel keeps the offset of the current value. If there is no current value, the offset is zero.
- The "Show code" view of a "Docs" page shows these arguments as C# expressions, such as `new DateOnly(2026, 6, 4)`.

A story can set the initial value with `<Arg>` (see [Configure The Initial Value Of The Component Parameter](#configure-the-initial-value-of-the-component-parameter)), like this.

```razor
<Arg For="_ => _.DateOnlyValue" Value="new DateOnly(2026, 6, 4)" />
```

## Configure The Control Type

You can change the control of a component parameter with the `<ArgType>` component inside the `<Stories>` component. The `For` lambda expression parameter of the `<ArgType>` component specifies the target parameter. The `Control` parameter of the `<ArgType>` component specifies the type of the control that the "Controls" panel uses for it.

For example, apply the `ControlType.Color` control type to the `BackgroundColor` parameter like this.

```razor
<Stories TComponent="Button">
    <ArgType For="_ => _.BackgroundColor" Control="ControlType.Color" />
    ...
```

Then you can specify the background color of the component with the color picker, like in the following picture.

![](https://raw.githubusercontent.com/jsakamoto/BlazingStory/main/assets/readme-images/control-type-colorpicker.png)

For another example, the following code makes the "Controls" panel use a dropdown list, instead of a radio button group, to choose a value of an `enum` type.

```razor
<Stories TComponent="Button">
    ....
    <ArgType For="_ => _.Size" Control="ControlType.Select" />
    ...
```

Then you will get the result in the following picture.

![](https://raw.githubusercontent.com/jsakamoto/BlazingStory/main/assets/readme-images/control-type-dropdownlist.png)

### Show A Parameter Without A Control

Starting from v1.0.0-preview.103, you can use `ControlType.None` to show a parameter in the "Controls" panel without letting users edit it. This is the same as `control: false` in Storybook.

```razor
<Stories TComponent="Button">
    <ArgType For="_ => _.Content" Control="ControlType.None" />
    ...
```

- The parameter stays in the "Controls" panel and in the parameter table of the "Docs" page.
- The "Controls" panel shows the current value of the parameter as text, with no input UI. A `RenderFragment` value is shown as its markup text. A null or unset value is shown as "-".
- The value set by the `DefaultValue` parameter of `<ArgType>` or by `<Arg>` of a story is shown as usual.
- If you give a [custom parameter controller](#provide-your-own-custom-parameter-controller) as the child content of `<ArgType>`, the custom controller is used instead.

To remove a parameter from the "Controls" panel completely, see [Hide A Parameter](#hide-a-parameter).

## Configure The Initial Value Of The Component Parameter

You can specify the initial value of a component parameter with the `<Arg>` component inside the `<Arguments>` render fragment parameter of the `<Story>` component, like this.

```razor
    ...
    <Story Name="Secondary">
        <Arguments>
            <Arg For="_ => _.Primary" Value="false" />
        </Arguments>
        ...
```

![](https://raw.githubusercontent.com/jsakamoto/BlazingStory/main/assets/readme-images/configure-arguments-arg.png)

## Hide A Parameter

Starting from v1.0.0-preview.103, you can hide a component parameter completely by setting the `Hidden` parameter of `<ArgType>` to `true`. This is the same as `table: { disable: true }` in Storybook.

```razor
<Stories TComponent="Button">
    <ArgType For="_ => _.ChildContent" Hidden="true" />
    ...
```

- The parameter is removed from both the "Controls" panel and the parameter table of the "Docs" page.
- The value set by the `DefaultValue` parameter of `<ArgType>` or by `<Arg>` of a story is still passed to the component. A value in the `args` query string of the URL is also passed. So a story can fix the value of a parameter and keep it out of sight. For example, it can hide `ChildContent` when it conflicts with another parameter such as `Content`.
- `Hidden` changes only what the UI shows. It does not change the API of the component. The [MCP server](./mcp-server-feature) still lists a hidden parameter in the result of the `getComponentParameters` tool.

`Hidden="true"` and `ControlType.None` work differently.

| Setting | Row of the parameter | Control in the "Controls" panel |
|---|---|---|
| `Control="ControlType.None"` | Stays in the "Controls" panel and the "Docs" page | None. The current value is shown as text. |
| `Hidden="true"` | Removed from the "Controls" panel and the "Docs" page | None |

`Hidden` and `Control` are separate settings, so you can set both on the same `<ArgType>`. A custom parameter controller or an addon can read this setting with the read-only `IComponentParameter.Hidden` property.

## Configure Component Parameters Of The `RenderFragment` Type

The "Controls" panel supports parameters of the `RenderFragment` type. For example, if a component has a `RenderFragment ChildContent` parameter, users can set text to that parameter from the "Controls" panel at runtime.

> [!NOTE]
> Currently, the "Controls" panel can set only text to a `RenderFragment` parameter. It cannot set a fragment that contains other components or HTML tags. This is a limitation of Blazing Story.

However, if you write the child content inside the component's markup in the `<Template>`, users cannot set text to that parameter from the "Controls" panel, because the markup already sets the `ChildContent` parameter.

```razor
    ...
    <Story Name="Default">

        <Template>
            <MyButton @attributes="context.Args">
                <!-- ❌ DON'T DO THIS! -->
                Click me
            </MyButton>
        </Template>
        ...
```

Instead, you should set the `ChildContent` parameter through the `<Arguments>` render fragment parameter of the `<Story>` component, like below.

```razor
    <!-- 👍 DO THIS! -->
    ...
    <Story Name="Default">

        <Arguments>
            <Arg For="_ => _.ChildContent" Value="_childContent" />
        </Arguments>

        <Template>
            <MyButton @attributes="context.Args">
            </MyButton>
        </Template>
        ...
@code
{
    RenderFragment _childContent = @<text>Click me</text>;
}
```

## Provide Your Own Custom Parameter Controller

Starting from v1.0.0-preview.87, when none of the built-in controls is a good fit for a particular parameter, you can supply **your own component** to act as that parameter's controller UI in the "Controls" panel. For example, you may have an `enum` type decorated with the `[Flags]` attribute that you want to edit with a set of checkboxes, or a parameter that needs a domain-specific editing experience that no `ControlType` value provides.

To use a custom controller, supply your component as the child content of the `<ArgType>` component, instead of specifying its `Control` parameter:

```razor
<Stories TComponent="Demo1Comp">
    <ArgType For="_ => _.TestEnum">
        <Demo1Controller />
    </ArgType>
    ...
```

### Implementing The Custom Controller Component

To make a component work as a parameter controller, derive it from the `ParameterControllerBase` class (which lives in the `BlazingStory.Addons.BuiltIns` assembly):

```razor
@using BlazingStory.Addons.BuiltIns.Panel.Controls.ParameterControllers.Controllers;
@inherits ParameterControllerBase
```

Deriving from `ParameterControllerBase` gives your component two things:

- The `this.Context` property (a `ParameterControllerContext`), through which you **read** the current parameter value and access its metadata.
- The `this.OnInputAsync(object? value)` method, which you call to **write** a new value back to the parameter when the user edits it through your UI.

The `ParameterControllerContext` exposes the following members:

| Member | Description |
|---|---|
| `Value` (`object?`) | The current value of the parameter. Cast it to the parameter's actual type to read it. |
| `Parameter` (`IComponentParameter`) | The metadata of the parameter this controller is bound to. |
| `Key` (`string`) | A unique key that identifies this controller instance (useful for element `id` and `name` attributes). |
| `OnInput` (`EventCallback`) | The callback invoked when the value changes. You normally don't use it directly. Call `OnInputAsync(...)` instead. |

### Example

The following controller renders one checkbox per flag of a `[Flags]` enum. It reads the current value from `this.Context.Value`, and writes the updated value back via `this.OnInputAsync(...)`:

```razor
@using BlazingStory.Addons.BuiltIns.Panel.Controls.ParameterControllers.Controllers;
@inherits ParameterControllerBase

@foreach (var name in this._EnumNames)
{
    var isChecked = GetValue().HasFlag(Enum.Parse<Demo1Enum1>(name));
    <div>
        <label>
            <input type="checkbox" value="@name" checked="@isChecked"
                   @onchange="@(arg => this.OnChange(name, arg))">
            <span>@name</span>
        </label>
    </div>
}

@code
{
    // The list of selectable flag values (excluding "None").
    private string[] _EnumNames = Array.Empty<string>();

    protected override void OnInitialized()
    {
        this._EnumNames = Enum.GetNames(typeof(Demo1Enum1)).Skip(1).ToArray();
    }

    // Read the current parameter value through this.Context.
    private Demo1Enum1 GetValue()
        => this.Context.Value == null ? Demo1Enum1.None : (Demo1Enum1)this.Context.Value;

    private async Task OnChange(string name, ChangeEventArgs arg)
    {
        var value = GetValue();
        var flag = Enum.Parse<Demo1Enum1>(name);
        if (bool.TryParse(arg.Value?.ToString(), out var isChecked))
        {
            // Set or clear the flag based on the checkbox state.
            value = isChecked ? (value | flag) : (value & ~flag);

            // Write the updated value back to the parameter.
            await this.OnInputAsync(value);
        }
    }
}
```

With this in place, the "Controls" panel uses your component to edit the parameter. Everything else, such as the story rendering and the initial value, keeps working as before.

Starting from v1.0.0-preview.103, an exception in your controller stops only its own row of the "Controls" panel. The row shows "This control stopped because of an error.", and the other rows keep working. The stopped row tries again when the value of its parameter changes.

### Reference Implementation

For a complete, working example, see the user-defined controller story in the Blazing Story repository:  
[BlazingStory/Tests/Fixtures/UserControllerStory1](https://github.com/jsakamoto/BlazingStory/tree/main/Tests/Fixtures/UserControllerStory1)
