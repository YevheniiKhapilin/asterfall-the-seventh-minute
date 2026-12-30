# Asterfall asset inventory

| Content | Source | Terms |
| --- | --- | --- |
| Dialogue, names, quest text and endings | Original writing in Tools/chronicle.py, exported to Chronicle.json and Story.md | All rights reserved |
| Character, world and creature designs | Original runtime geometry and joint animation in Actors, Brushwork, Wayfarer, BeastRig, Choreography, Carving, Land, Echoes, Arms, FirstPerson and Mantles | Art reserved, implementation MIT |
| Materials, sky and UI | Original shaders in Assets/Resources and the dial, guide and interface scripts | Artwork reserved, implementation MIT |
| Wind and effects | Original generated audio in Encounters and Game | Audio reserved, implementation MIT |
| Previews and art references | In-engine captures of this project | All rights reserved |
| Unity runtime meshes, fonts, APIs, packages and libraries | Editor installation and dependencies in Packages/manifest.json and packages-lock.json | Unity and package licenses. Do not redistribute editor files. Distribution archives include package notices. |

No reference-game artwork or imported commercial asset packs are included.

## Fonts

Alegreya Sans Medium and Bold by The Alegreya Sans Project Authors and Spectral SemiBold by The Spectral Project Authors are unmodified TrueType files under SIL OFL 1.1. The fonts and license texts are in Assets/Resources/Type. Include both license texts with player archives. Sources are [Alegreya Sans](https://github.com/google/fonts/tree/main/ofl/alegreyasans) and [Spectral](https://github.com/google/fonts/tree/main/ofl/spectral).

### Current interface

Source Sans 3 Regular and Semibold 3.052 are unmodified Adobe builds from [Source Sans](https://github.com/adobe-fonts/source-sans/tree/release/TTF). Alegreya Bold 2.009 is a static 700-weight instance of [Alegreya](https://github.com/google/fonts/tree/main/ofl/alegreya), generated with fontTools 4.60.2 using the variable font and the option `wght=700 --update-name-table`. Both families are under SIL OFL 1.1. Retain the [Source Sans license](Assets/Resources/Type/source-sans-3-OFL.txt) and [Alegreya license](Assets/Resources/Type/alegreya-OFL.txt). The previous font files stay in the project for compatibility.

The shared IMGUI styles use the TrueType fonts. Dynamic TextMeshPro Body, Label and Heading assets are configured by Assets/Editor/AsterType.cs. TMP_SDF-Mobile.shader and TMPro_Properties.cginc come from the installed Unity uGUI TMP Essential Resources package with whitespace normalized. The [Unity package notice](Assets/Resources/Type/UGUI-Notice.txt) applies to these files. The original code license does not apply to third-party fonts or shaders.
