# 🗺️ Map component

1. Add Map to the blazor page
```Razor
<Map height="100vh" width="100vw"/>
```
2. Working with map bootstrap

```Razor
<Map workingWithBootstrap="true" height="100vh" width="100vw"/>
```
3. Working with map reference

```Razor
<Map @ref=map height="100vh" width="100vw"/>
```

```C#
@code {
    Map? map;
}
```



# 🧭 Map configuration


The loadParameter parameter of the Map component allows you to configure the map at initialization. The initialization parameters are:

 - 📍 ``Location`` of the center of the displayed map (View of Map):
```Razor
<Map loadParameters="@loadParameters" height="100vh" width="100vw" workingWithBootstrap="true"/>
```
```C#
      	LoadParameters loadParameters = new LoadParameters()
	    {
	        location = new Location() // Center of the Map View
	        {
	            latitude = 44.4435381,
	            longitude = 26.0945783,
	        },
	    };
```
- 🔍 ``Zoom Level``
```Razor
<Map loadParameters="@loadParameters" height="100vh" width="100vw" workingWithBootstrap="true"/>
```
```C#
	   LoadParameters loadParameters = new LoadParameters()
	   {
	       location = new Location() // Center of the Map View
	       {
	           latitude = 44.4435381,
	           longitude = 26.0945783,
	       },
	       zoomLevel = 14, //zoom level
	   };
```
- 🎛️ Configuring ``map controls``
```Razor
<Map loadParameters="@loadParameters" height="100vh" width="100vw" workingWithBootstrap="true"/>
```
```C#
	  LoadParameters loadParameters = new LoadParameters()
	  {
		    mapControls = new MapControls()
			{
				layerList = new LayerList() { position = Position.topRight },
				scaleBar = new ScaleBar()
				{
					position = Position.bottomRight,
					unitOfScaleBar = UnitOfScaleBar.metric
				},
	  		}
	  };
```    

- ℹ️ `Attribution`. Management of map attributes:
```Razor
<Map loadParameters="@loadParameters" height="100vh" width="100vw" workingWithBootstrap="true"/>
```
```C#
      LoadParameters loadParameters = new LoadParameters()
      {
          showAttribution = false,    //true implicit. if set to false, attributionControl will not be displayed
      }
```
[more about Attribution](https://github.com/ichim/LeafletForBlazor-NuGet/tree/main/WASM/Basic/Attribution#%E2%84%B9%EF%B8%8F-attribution)

- Settings `Basemap` Layers
```Razor
<Map loadParameters="@loadParameters" height="100vh" width="100vw" workingWithBootstrap="true"/>
```
```C#
    LoadParameters loadParameters = new LoadParameters()
    {
        /* Default Basemap Layers */
        basemapLayers = new List<BasemapLayer>()
        {
              new BasemapLayer()
              {
                  title = "Topo",
                  url = "https://{s}.tile.opentopomap.org/{z}/{x}/{y}.png"
              }
          }
    };
```

[more about Basemap Layers](https://github.com/ichim/LeafletForBlazor-NuGet/tree/main/WASM/Basic/Basemaps#basemap-layers)
