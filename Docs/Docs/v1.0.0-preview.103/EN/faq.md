# Frequently Asked Questions

## How Can I Write Or Configure Addons?

Implement the `IAddon` interface and register your addon in the `OnInitialize` callback of the `BlazingStoryApp` component. See [Addons Overview](./addons/overview) and [Creating Custom Addons](./addons/creating-addons) for details.

## Why Does The Actions Panel Show An Empty Object For Event Arguments After I Publish The App?

The "Actions" panel logs the events of a component, together with their event arguments. It reads the properties of each event argument object by reflection, and shows them as JSON.

When you publish a Blazing Story app that runs on Blazor WebAssembly, the IL trimmer removes the code that the app does not seem to use. The IL trimmer cannot see that the "Actions" panel reads the properties of an event argument type by reflection, so it may remove those properties. Then the "Actions" panel shows an empty object, `{}`, for the event arguments of that type.

This is easy to miss. The IL trimmer runs only when you publish the app with `dotnet publish`. While you run the app with `dotnet run` or `dotnet watch`, the "Actions" panel shows every property as usual.

Starting from v1.0.0-preview.71, Blazing Story itself keeps the event argument types of the `Microsoft.AspNetCore.Components.Web` namespace, such as `MouseEventArgs`, `KeyboardEventArgs`, and `PointerEventArgs`. So these types work without any setting in your app.

Other event argument types can still lose their properties. For example, a component library that is marked as trimmable (`<IsTrimmable>true</IsTrimmable>`) may define its own event argument type, and Blazing Story does not keep such a type. To keep it, add an ILLink descriptor file to your Blazing Story app project, and list the type in it.

```xml title="📄 ILLink.Descriptors.xml"
<linker>
  <assembly fullname="SomeComponentLibrary">
    <type fullname="SomeComponentLibrary.SomeEventArgs" preserve="all" />
  </assembly>
</linker>
```

The `fullname` attribute of the `<assembly>` element is the name of the assembly that defines the type. The `fullname` attribute of the `<type>` element is the full name of the type, including its namespace.

Then pass the file to the IL trimmer with the `TrimmerRootDescriptor` item in the project file of your Blazing Story app.

```xml title="📄 MyBlazorWasmApp1.Stories.csproj"
<ItemGroup>
  <TrimmerRootDescriptor Include="ILLink.Descriptors.xml" />
</ItemGroup>
```
