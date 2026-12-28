# ℹ️ Attribution

The Attribution class provides the methods needed to interact with the map's attributionControl.

<img width="605" height="77" alt="image" src="https://github.com/user-attachments/assets/7906f4a9-abfc-4c94-a2f6-6b0df4bc2bf5" />

The following examples are based on:

```Razor
<Map @ref=map height="100vh" width="100vw"/>
```

```C#
@code {
    Map? map;
}
```

Where `map` is a reference to the `Map` component.

## Remove

The Remove method has two forms:

1. Remove(), which allows the attributionControl to be completely removed.

        private async Task removeAttribution()
        {
            if (map != null)
            {
                await map.Attribution.Remove();
            }
        }

2. Remove(string attribution), which allows the removal of a specific existing element (attribution) from the attributionControl.

        private async Task removeAttributionItem()
        {
            if (map != null)
            {
                await map.Attribution.Remove("MyMap");
            }
        }

## Add

Allows adding an attribution element to the map's attributionControl:

            private async Task addAttribution()
            {
                if (map != null)
                {
                    await map.Attribution.Add("MyMap");
                }
            }

## RemovePrefix

This method allows for the removal of the attribute referencing the map technology (Leaflet). Although this attribute can be removed, it is nonetheless recommended to acknowledge the developer's contribution to the Leaflet.js technology.

            private async Task removePrefix()
            {
                if (map != null)
                {
                    await map.Attribution.RemovePrefix();
                }
            }

## SetPrefix

Allows adding a prefix to attributionControl:

            private async Task setPrefix()
            {
                if (map != null)
                {
                    await map.Attribution.SetPrefix("<img style='height: 14px;weight:14px;' src = 'http://localhost:5234/icons/leaflet.png'>LeafletForBlazor</img>");
                }
            }
        
