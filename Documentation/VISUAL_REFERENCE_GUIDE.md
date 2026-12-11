# DXR Cockpit Simulator — Visual Reference & Art Direction Guide (Phase 0)

**Studio:** DXR Studios  
**Phase Status:** Phase 0 — Visual Analysis & Art Direction Specification  
**Preserved Reference Folder:** `Documentation/References/`

---

## 1. Reference Audit & Preservation Status

| Reference | File Location | Status | Notes |
| :--- | :--- | :--- | :--- |
| **Reference Image 1** | `Documentation/References/ref_01_rhd_cockpit_photo.png` | **PENDING UPLOAD** (Not included in Phase 0 attachment payload) | Original right-hand-drive premium black & cognac leather cockpit photograph. All required characteristics from the Phase 0 brief are documented below and ready for final cross-verification once uploaded. |
| **Reference Image 2** | `Documentation/References/ref_02_dxr_cockpit_concept.png` | **PRESERVED & ANALYZED** (2.2 MB PNG) | DXR Cockpit concept render establishing interior proportions, panoramic DXR infotainment & dual-dial instrument cluster layout, lighting balance, right side mirror framing, and exterior coastal highway fidelity. |

> **CRITICAL RULE:** Neither reference image may ever be rendered as a flat 2D backdrop or cockpit billboard inside Unity. Both serve exclusively as 3D modeling, PBR shading, lighting, and UI-proportion references for original DXR 3D assets.

---

## 2. Detailed Visual Analysis of Reference Image 2 (`ref_02_dxr_cockpit_concept.png`)

### 2.1 Camera Framing & Spatial Composition (RHD Driver Perspective)
- **Layout:** Authentic **Right-Hand-Drive (RHD)** cockpit. The driver sits on the right side facing the steering wheel, instrument cluster, and windshield center-right lane perspective.
- **Vertical Balance:**
  - Top ~18%: Front windshield revealing a multi-lane coastal highway, metal guardrails, ahead traffic sedan, shoreline trees, calm reflective lake/sea to the right, and layered misty mountains beneath warm golden-hour sunlight.
  - Middle ~52%: Wide horizontal panoramic glass display housing (left-to-right seamless bezel spanning DXR Infotainment on left + Instrument Cluster directly behind steering wheel), flanked by brushed metallic dashboard trim, central slim air vents, hazard switch, dual-zone climate touch strip, right A-pillar air vent, and right door window/mirror controls.
  - Bottom ~30%: Steering wheel lower chrome spoke, perforated cognac leather driver seat bolster, piano-black center console with rotary dial & shifter island on the left, and cognac door armrest with storage switch on the right.
- **Right Side Mirror:** Clearly visible through the right front side window; angled to reflect the trailing highway guardrail, asphalt lanes, and sky horizon—confirming real-time mirror reflection is essential to cockpit immersion.

### 2.2 Interior Materials & PBR Shading Targets

| Surface Zone | Visual Characteristics in Reference | Target Unity URP PBR Parameters |
| :--- | :--- | :--- |
| **Upper Dashboard & Steering Rim** | Fine-grain matte charcoal/obsidian leather with soft low-contrast sheen and subtle stitched seams. | Albedo `#1A1D22`, Metallic `0.0`, Smoothness `0.28–0.35`, tiling micro-leather Normal Map. |
| **Seats, Lower Dash, Door Armrest & Console Armrest** | Rich warm cognac/saddle tan leather; driver seat bolster features crisp micro-perforation pattern and pale contrast stitching. | Albedo `#8F542E`–`#A56236`, Metallic `0.0`, Smoothness `0.32–0.42`, Perforated Normal + AO Mask on seat insert. |
| **Dashboard Horizontal Trim Strip** | Brushed dark gunmetal / anodized titanium horizontal band running across dash and right door shoulder. | Albedo `#3A3F47`, Metallic `0.85`, Smoothness `0.55–0.65`, directional brushed-metal Normal Map. |
| **Steering Spokes, Dial Bezel & Console Trim** | Satin machined silver / brushed chrome structural accents (clean geometric center hub with ZERO manufacturer emblem). | Albedo `#C8CED6`, Metallic `0.92`, Smoothness `0.72–0.80`. |
| **Center Console Island & Display Bezel** | High-gloss piano black acrylic/glass surround catching crisp sky and cabin reflections. | Albedo `#0A0C10`, Metallic `0.05`, Smoothness `0.90–0.95` (URP Clear Coat enabled on High quality tier). |
| **Right Door Speaker Grille** | Intricate machined metallic mesh pattern angled along the upper door shoulder. | Albedo `#6A7078`, Metallic `0.88`, Smoothness `0.62`, high-frequency perforated alpha/normal map. |
| **Panoramic Display Glass** | Anti-glare dark glass panel with self-emissive OLED black levels so cockpit UI remains razor-sharp in bright daylight and rich at night. | Base `#05070B`, Emissive driven by live UI RenderTexture, Smoothness `0.88`, low Fresnel reflection. |

### 2.3 Panoramic Display & Instrument Cluster Breakdown

1. **Left Section — DXR Smart Infotainment System:**
   - Top bar: `<- DXR` brand header on left; clock (`5:24 PM`) and connectivity/battery status indicators on right.
   - Left vertical navigation rail: `Now Playing` (highlighted pill), `Library`, `Playlists`, `Settings`.
   - Center Now Playing panel: Square album art with subtle glow, bold track title, artist/studio metadata, single/year tag, thin linear progress scrubber with elapsed/total time, and crisp transport icons (`Shuffle`, `Previous`, `Play/Pause`, `Next`, `Repeat`).
   - Right Lyrics pane: Docked synchronized lyrics panel with high-contrast bright white/ice-blue active line and stepped opacity fade on upcoming lines.
2. **Right Section — Instrument Cluster (Behind Steering Wheel):**
   - **Left Dial:** Analog-style high-DPI Tachometer (`0–8 x1000 RPM`), glowing red pointer needle, redline zone (`7–8`), flanked below by two compact circular sub-gauges (coolant temperature & oil pressure).
   - **Center Telemetry Column:** Top green headlight telltale + gear indicator (`R / N / 1 / 2 / 3 / 4 / 5` for DXR's manual H-pattern transmission — **note:** the concept render shows `D`, which will intentionally be replaced by live manual H-pattern gear states per Section 7 of the master specification), large crisp digital speed readout (`km/h`), and bottom `Trip 1` + `ODO` telemetry.
   - **Right Dial:** Analog-style Speedometer (`0–260 km/h`), glowing red pointer needle, flanked below by compact circular sub-gauges (fuel level & secondary temp/voltage).

### 2.4 Center Console Adaptation for Manual H-Pattern Gearbox
- Reference Image 2 depicts a modern rotary dial + automatic-style toggle selector on the piano-black center console.
- Per **Section 7 (Manual Transmission Architecture)**, DXR's original 3D center console design in Phase 1 will preserve the exact piano-black surround, brushed metallic trim, and rotary infotainment controller aesthetic while integrating an authentic **stitched-leather manual H-pattern gear lever (`R-1-2-3-4-5`)** with a metallic shift gate collar and visible footwell 3-pedal assembly (`Clutch`, `Brake`, `Accelerator`).

### 2.5 Exterior Scenery & Lighting Direction
- **Daytime / Golden Hour (Reference 2):** Warm directional sun at low-to-mid elevation casting crisp dashboard rim highlights and warm road sheen, cool atmospheric haze over distant mountains, subtle depth-of-field / atmospheric perspective across water and roadside treeline.
- **Nighttime (Architectural Target):** Deep navy-black sky, real URP projector headlight cones illuminating asphalt lane markings and metal guardrails, crisp emissive cluster & DXR infotainment glow, subtle customizable cabin ambient light piping under the brushed metal dash strip and footwells (Blue, Purple, Red, White, Cyan, Warm Amber), and wet-road specular reflections of streetlights and headlights.

---

## 3. Reference Image 1 Requirements Checklist (To Cross-Verify Upon Upload)

All mandatory characteristics from Reference Image 1 (to be verified against `ref_01_rhd_cockpit_photo.png` once uploaded):
- [ ] Right-hand-drive cabin symmetry and steering column offset
- [ ] Premium black & cognac/brown leather dual-tone material split
- [ ] Detailed multi-function steering wheel rim thickness, grip contours, and thumb switches
- [ ] Dashboard-spanning continuous display housing proportions
- [ ] Instrument cluster visibility aperture through steering wheel upper arc
- [ ] Wide layered dashboard depth and upper defroster vent grille
- [ ] Center console slope, wireless pad recess, and manual shifter ergonomics
- [ ] Right door panel contour, speaker grille, mirror toggle, and window switch cluster
- [ ] Front windshield rake angle, A-pillar width (balanced for realistic road view without blind-spot clutter)
- [ ] Exterior side mirror housing shape and reflection framing
- [ ] Realistic perforated seat bolsters and contrast stitching
- [ ] Metallic, brushed gunmetal, and glossy piano-black trim transitions

---

## 4. Originality & Zero-Branding Guardrails

- **No OEM Logos:** The steering wheel center hub MUST remain clean sculpted leather/metal or display an original **DXR** geometric crest—never any real-world automaker badge.
- **Original Geometry:** Steering wheel spokes, air vent louvers, door switch housings, and center console contours must be originally modeled for DXR Studios using the references purely for aesthetic harmony, ergonomic scale, and material realism.
