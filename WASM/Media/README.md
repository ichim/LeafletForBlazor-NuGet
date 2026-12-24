# Media

1. [ImageBuilder](#imagebuilder)
1. [VideoBuilder](#videobuilder)
1. [SvgBuilder](#svgbuilder)



## ImageBuilder

###  Adding an image to the current map bounds

Handles the **OnAfterMapLoaded** event and retrieves the **Map** instance from the event arguments via a cast (args.sender as Map). It then uses the fluent **Media.ImageBuilder** API to load an image from the specified URL and add it to the map with **AddAsync()**. Since no explicit geographic bounds are provided, the image is automatically placed within the map's current viewport bounds. Each successful call returns a unique integer key, automatically incremented with every added media element.

```C#
    private async Task OnAfterMapLoaded(MapEventArgs args)
    {
        var map = args.sender as Map; 
        int key = await map!.Media.ImageBuilder("http://....jpg").AddAsync(); //The image will be included within the current bounds of the map.
        //key is incremented with each AddAsync
    }
```

###  Adding an image within explicit geographic bounds

Same event handler and map retrieval pattern as above, but here the image is constrained to a specific geographic bounding box through the **Within(...)** method. The four arguments define the bounding rectangle as latitude/longitude pairs (southwest corner followed by northeast corner), and the image is rendered within that extent instead of the visible viewport. The returned key behaves identically: it auto-increments with each **AddAsync()** call.

```C#
    private async Task OnAfterMapLoaded(MapEventArgs args)
    {
        var map = args.sender as Map; 
        int key = await map!.Media.ImageBuilder("http://....jpg").Within(44.48508643958794, 26.022136473403073, 44.37271599716309, 26.181915011352785).AddAsync(); 
         //key is incremented with each AddAsync
    }
```

### Adding an image with a user-defined key

This variant overrides the default auto-increment behavior by calling **WithKey(10)** before **AddAsync()**, explicitly assigning the value 10 as the identifier for the added image. The method still returns the key, but rather than generating a sequential value, it returns the custom key specified in the builder chain.

```C#
    private async Task OnAfterMapLoaded(MapEventArgs args)
    {
        var map = args.sender as Map; 
        int key = await map!.Media.ImageBuilder("http://....jpg").WithKey(10).AddAsync(); 
         //key will be 10
    }
```

### Removing media by key and type

Handles the **OnAfterMapLoaded** event and retrieves the Map instance by casting args.sender. It then calls the asynchronous **Media.Remove** method, passing an explicit media key (10) together with the **MediaType.Image** enumeration value. This removes the previously added image identified by that key from the map, targeting only media of the image type. The key must match the one returned (or assigned) when the media was added via the builder API.

```C#
  private async Task OnAfterMapLoaded(MapEventArgs args)
  {
      var map = args.sender as Map; 
	  int key = 10;
      await map!.Media.Remove(key, LeafletForBlazor.techs.core.Media.MediaType.Image);
  }
```

<img width="3282" height="1850" alt="image" src="https://github.com/user-attachments/assets/49820b76-044f-4223-b7d5-1d9947b8aa9e" />

### Settings

You can perform the following configurations for ImageBuilder:

| Property              | Type      | Default                   | Description                                                                                                                                          |
| --------------------- | --------- | ------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------- |
| `opacity`             | `double`  | `0.8`                    | Opacity of the overlay image (`0` = fully transparent, `1` = fully opaque).                                                                          |
| `alt`                 | `string`  |      | Alternative text for the image, used for accessibility (e.g., screen readers).                                                                       |
| `crossOrigin`         | `bool`    | `true`                    | Enables cross-origin loading of the image. Required to avoid tainting the canvas, which would block manipulation.                                    |
| `errorOverlayUrl`     | `string`  | `""`                      | URL of a fallback image displayed when the main image fails to load.                                                                                 |
| `zIndex`              | `int`     |                        | Stacking order of the overlay among other map elements.                                                                                              |
| `className`           | `string`  | `"custom-overlay"`        | Custom CSS class(es) applied to the overlay's `<img>` element.                                                                                       |
| `interactive`         | `bool`    | `true`                    | Determines whether the overlay responds to mouse and touch events.                                                                                   |
| `bubblingMouseEvents` | `bool`    | `true`                    | Determines whether mouse events originating on the overlay propagate up to the map (`L.Map`).                                                        |
| `attribution`         | `string`  |  | Attribution text displayed in the attribution control (map corner).                                                                                  |
| `pane`                | `MapPane` | `overlayPane`     | The DOM pane in which the overlay is rendered. Available options: `tilePane`, `overlayPane`, `shadowPane`, `markerPane`, `tooltipPane`, `popupPane`. |

#### _Default values_

If you wish to keep the default values ​​of ImageBuilder, do not call the Settings() method.

#### _Override the default values_

```C#
var imgSettings = new LeafletForBlazor.techs.core.Media.ImageSettings() { opacity = 0.4, pane = MapPane.tooltipPane };
int key = await map!.Media.ImageBuilder("https://....jpg").Settings(imgSettings).AddAsync();
```

## VideoBuilder

###  Adding a video to the current map bounds

Handles the **OnAfterMapLoaded** event and retrieves the **Map** instance from the event arguments via a cast (args.sender as Map). It then uses the fluent **Media.ImageBuilder** API to load a video from the specified URL and add it to the map with **AddAsync()**. Since no explicit geographic bounds are provided, the video is automatically placed within the map's current viewport bounds. Each successful call returns a unique integer key, automatically incremented with every added media element.

```C#
    private async Task OnAfterMapLoaded(MapEventArgs args)
    {
        var map = args.sender as Map; 
        int key = await map!.Media.VideoBuilder("http://....mp4").AddAsync(); //The video will be included within the current bounds of the map.
        //key is incremented with each AddAsync
    }
```

###  Adding a vidor within explicit geographic bounds

Same event handler and map retrieval pattern as above, but here the video is constrained to a specific geographic bounding box through the **Within(...)** method. The four arguments define the bounding rectangle as latitude/longitude pairs (southwest corner followed by northeast corner), and the video is rendered within that extent instead of the visible viewport. The returned key behaves identically: it auto-increments with each **AddAsync()** call.

```C#
    private async Task OnAfterMapLoaded(MapEventArgs args)
    {
        var map = args.sender as Map; 
        int key = await map!.Media.VideoBuilder("http://....mp4").Within(44.48508643958794, 26.022136473403073, 44.37271599716309, 26.181915011352785).AddAsync(); 
         //key is incremented with each AddAsync
    }
```

### Adding a video with a user-defined key

This variant overrides the default auto-increment behavior by calling **WithKey(10)** before **AddAsync()**, explicitly assigning the value 10 as the identifier for the added video. The method still returns the key, but rather than generating a sequential value, it returns the custom key specified in the builder chain.

```C#
    private async Task OnAfterMapLoaded(MapEventArgs args)
    {
        var map = args.sender as Map; 
        int key = await map!.Media.VideoBuilder("http://....mp4").WithKey(10).AddAsync(); 
         //key will be 10
    }
```

### Removing media by key and type

Handles the **OnAfterMapLoaded** event and retrieves the Map instance by casting args.sender. It then calls the asynchronous **Media.Remove** method, passing an explicit media key (10) together with the **MediaType.Image** enumeration value. This removes the previously added video identified by that key from the map, targeting only media of the video type. The key must match the one returned (or assigned) when the media was added via the builder API.

```C#
  private async Task OnAfterMapLoaded(MapEventArgs args)
  {
      var map = args.sender as Map; 
	  int key = 10;
      await map!.Media.Remove(key, LeafletForBlazor.techs.core.Media.MediaType.Video);
  }
```
![VideoBuilder](https://raw.githubusercontent.com/ichim/LeafletForBlazor-nuget/main/docs/gifs/VideoBuilder.gif)

### Settings

You can perform the following configurations for VideoBuilder:

| Property              | Type      | Default                | Description                                                                                                                                          |
| --------------------- | --------- | ---------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------- |
| `autoplay`            | `bool`    | `true`                 | Start the video playback automatically when the overlay is added to the map.                                                                         |
| `loop`                | `bool`    | `true`                 | Replay the video from the beginning when playback reaches the end.                                                                                   |
| `muted`               | `bool`    | `true`                 | Mute the video by default. Typically required so `autoplay` works under most browser policies.                                                       |
| `playsInline`         | `bool`    | `true`                 | Play the video inline (embedded in the page) instead of opening the native fullscreen player on mobile devices.                                      |
| `opacity`             | `double`  | `0.85`                 | Opacity of the overlay video (`0` = fully transparent, `1` = fully opaque).                                                                          |
| `alt`                 | `string`  |   | Alternative text for the video, used for accessibility (e.g., screen readers).                                                                       |
| `crossOrigin`         | `bool`    | `true`                 | Enables cross-origin loading of the video content. Required to avoid tainting the canvas, which would block manipulation.                            |
| `zIndex`              | `int`     |                  | Stacking order of the overlay among other map elements.                                                                                              |
| `className`           | `string`  | `"custom-overlay"`     | Custom CSS class(es) applied to the overlay's `<video>` element.                                                                                     |
| `interactive`         | `bool`    | `true`                 | Determines whether the overlay responds to mouse and touch events.                                                                                   |
| `bubblingMouseEvents` | `bool`    | `true`                 | Determines whether mouse events originating on the overlay propagate up to the map (`L.Map`).                                                        |
| `attribution`         | `string`  |  | Attribution text displayed in the attribution control (map corner).                                                                                  |
| `pane`                | `MapPane` | `overlayPane`  | The DOM pane in which the overlay is rendered. Available options: `tilePane`, `overlayPane`, `shadowPane`, `markerPane`, `tooltipPane`, `popupPane`. |

#### _Default values_

If you wish to keep the default values ​​of ImageBuilder, do not call the Settings() method.

#### _Override the default values_

```C#
var videoSettings = new LeafletForBlazor.techs.core.Media.VideoSettings() { opacity = 0.4, pane = MapPane.tooltipPane };
int key = await map!.Media.ImageBuilder("https://....mp4").Settings(videoSettings).AddAsync();
```

## SvgBuilder

```C#
await map!.Media.SvgBuilder("<polygon  style='fill-opacity:0.42;stroke:red;stroke-width:2' points='20,20 40,30 50,10 60,'/>").AddAsync();
```

