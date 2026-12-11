RetroComputer - README

CONTENTS
- Models/RetroComputer.fbx: the mesh. Units in meters (1 unit = 1 m), real-world size, pivot at bottom center.
- Prefabs/RetroComputer.prefab: single model with material and BoxCollider.
- Materials/URP/M_RetroComputer.mat: Universal Render Pipeline/Lit (used by the prefabs).
- 2 extra color variants: Materials/URP/M_RetroComputer_V*.mat (and BuiltIn versions). Drag one onto the prefab.
- Materials/BuiltIn/M_RetroComputer_BuiltIn.mat: Standard shader for the Built-in Render Pipeline.
- Textures: PNG, metallic workflow. BaseColor (sRGB), MetallicSmoothness (R = metallic, A = smoothness),
  Normal_OpenGL (imported as Normal map), AO (occlusion), Height (parallax).
- Scenes/Demo_RetroComputer.unity: demo scene with the prefabs and every color variant.

RENDER PIPELINES
- URP: works out of the box (Unity 6 default).
- Built-in: select the prefabs and assign Materials/BuiltIn/M_RetroComputer_BuiltIn.mat to the MeshRenderer.
- HDRP: create an HDRP/Lit material and assign BaseColor -> Base Map, Normal_OpenGL -> Normal Map,
  MetallicSmoothness -> Mask Map (metallic in R, smoothness in A; set AO via the AO texture).

SMALL PROPS AND SSAO
- The model is real-world size (a few centimeters). URP's Screen Space Ambient Occlusion with its default
  Radius (0.3 m) darkens small props with noisy spots. On your Renderer asset set SSAO Radius to about 0.02,
  or disable SSAO, when the camera is close to small props.

SUPPORT
- Contact through the publisher page on the Asset Store.
