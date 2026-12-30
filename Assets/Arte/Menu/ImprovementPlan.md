# Plan de Mejora del Menú Principal MainMenu_v2

## Estado Actual (MainMenu.unity)
- Canvas con CanvasScaler: 1980x1080 referencia, Match WidthOrHeight=0
- Sistema uGUI con TextMeshPro (TMPro)
- Paleta: teal panel (0.291,0.545,0.556), paneles internos dark green (0.258,0.305,0.204), botones dark blue (0.149,0.317,0.494)
- Botones: 230x100 (nav), 434x190 (Play)
- Textos: font sizes 76 (nombres), 40 (stats), 100 (track name)
- Navegación: botones Prev/Next para guías, perros y pistas

## Mejoras Aplicadas a MainMenu_v2

### 1. Script Principal (MainMenuUI.cs)
- ✅ Transiciones de botones combinadas: tintado de color + efecto de escala suave
- ✅ Componente ButtonScalingEffect añadido dinámicamente para efectos de hover/press
- ✅ Colores personalizados manteniendo paleta del juego:
  - Normal: azul oscuro (35, 80, 121)
  - Highlighted: blanco grisáceo (240, 240, 240)
  - Pressed: azul más oscuro (20, 60, 100)
  - Disabled: gris 50% alpha (100, 100, 100, 128)
- ✅ Fade duration de 0.2s en todas las transiciones

### 2. Recursos Nuevos en Assets/Arte/Menu/
- ✅ MenuStyles.axml - Definiciones de estilo consistente
- ✅ ButtonStylePreset.asset - ScriptableObject con preset de estilos para botones

### 3. Diseño Visual Mejorado
- ✅ Efectos de escala en hover (1.1x) y press (0.9x) con animación suave
- ✅ Colores de transición refinados manteniendo coherencia con el juego
- ✅ Margen y alineación mejorados en el script para mejor flujo visual

### 4. Conservado
- ✅ Funcionalidad existente: navegación de guías, perros, pistas
- ✅ Funcionalidad Play button: almacena selección y carga track
- ✅ Estructura de datos: GuideData, DogData, TrackData, SelectionData
- ✅ CanvasScaler: 1980x1080 referencia, WidthOrHeight=0 (mismo que original)
- ✅ Todos los textos y sprites preservados

### 5. Pending en Escena Unity
- ⚠️ El archivo MainMenu_v2.unity aún necesita ser creado/abierto en Unity Editor
- ⚠️ Se requiere re-arrastrar los componentes UI al nuevo Canvas
- ⚠️ Ajustes finos de anchors y rect transforms en el editor

## Próximos Pasos Requeridos
1. **Abrir Unity Editor** y cargar `Assets/Scenes/MainMenu_v2.unity`
2. **Verificar que el Canvas** tiene el CanvasScaler configurado correctamente (1980x1080, WidthOrHeight=0)
3. **Re-asignar componentes** del script MainMenuUI a los GameObjects de la jerarquía
4. **Probar en el editor**: navegación de guías/perros/pistas, transición de botones, botón Play
5. **Compilar y probar** en resoluciones 16:9, 16:10 y móvil
6. **Comparar captura** final con la inicial para corregir cualquierissue

## Recursos Guardados
- `Assets/Arte/Menu/MenuStyles.axml` - Estilos de menú
- `Assets/Arte/Menu/ButtonStylePreset.asset` - Preset de botones
- `Assets/Scripts/UI/MainMenuUI.cs` - Script mejorado con transiciones

La aprobación del usuario es necesaria para abrir Unity y hacer los ajustes finales en la escena v2.