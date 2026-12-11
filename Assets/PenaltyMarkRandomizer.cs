using System;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.Perception.Randomization.Randomizers;

// Picks a different penalty-mark shape every frame by swapping the field-line texture of the decal.
// Each texture in "Field Textures" is the whole field (Assets/Material/PenaltyMarks/penalty_*.png); they differ
// only in the two penalty marks (original plus, round disks, crosses). All lines stay at the same place, so the
// labels from PostProcessing (data/field_layout.json) remain correct.
// Uses the same decals as the Field Line Randomizer (objects with a FieldLineRandomizerTag).
[Serializable]
[AddRandomizerMenu("NomadZ/Penalty Mark Randomizer")]
public class PenaltyMarkRandomizer : Randomizer
{
    [Tooltip("Field textures to choose from, one per frame (Assets/Material/PenaltyMarks)")]
    public Texture2D[] fieldTextures;

    [Tooltip("HDRP decal shader property holding the field-line texture")]
    public string textureProperty = "_BaseColorMap";

    // Runtime copy of the decal material, so the material asset on disk is never changed.
    Material m_Instance;

    protected override void OnIterationStart()
    {
        if (fieldTextures == null || fieldTextures.Length == 0)
        {
            Debug.LogWarning("PenaltyMarkRandomizer: no field textures assigned");
            return;
        }
        var texture = fieldTextures[UnityEngine.Random.Range(0, fieldTextures.Length)];

        foreach (var tag in tagManager.Query<FieldLineRandomizerTag>())
        {
            foreach (var decal in tag.GetComponentsInChildren<DecalProjector>())
            {
                if (m_Instance == null)
                    m_Instance = new Material(decal.material) { name = decal.material.name + " (penalty randomized)" };
                decal.material = m_Instance;
            }
        }
        if (m_Instance != null)
            m_Instance.SetTexture(textureProperty, texture);
    }
}
