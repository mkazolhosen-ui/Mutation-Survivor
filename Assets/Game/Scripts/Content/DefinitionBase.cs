using System.Collections.Generic;
using UnityEngine;

namespace MutationSurvivor.Content
{
    /// <summary>
    /// Base for all authored, read-only definitions (weapons, enemies, mutations, ...).
    /// Rules (see ARCHITECTURE.md): definitions are immutable at runtime; per-run mutable state lives in
    /// separate plain C# runtime classes created from a definition; every definition has a stable unique Id;
    /// every definition implements <see cref="Validate"/>, which the editor tests run over all assets.
    /// </summary>
    public abstract class DefinitionBase : ScriptableObject
    {
        [SerializeField] private string id;

        /// <summary>Stable identifier, e.g. "actor.placeholder_player". Never reuse or rename once shipped (saves/telemetry).</summary>
        public string Id => id;

        public virtual void Validate(List<string> errors)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                errors.Add($"{name} ({GetType().Name}): Id is empty.");
            }
        }
    }
}
