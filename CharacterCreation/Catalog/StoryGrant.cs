using System.Collections.Generic;
using System.Linq;

namespace CulturedStartReloaded.CharacterCreation.Catalog
{
    /// <summary>What one Story Start answer gives. Targets are game string ids, so this file binds no game type.</summary>
    public enum GrantKind { Skill, Attribute, Focus, Trait, Gold, Troops, GearKind, Relation, Item }

    public sealed record StoryGrant(GrantKind Kind, string? Target, int Amount)
    {
        /// <summary>
        ///     What the grant is worth, so every answer in a scene can be held to the same total
        ///     and no path through the scenes is a trap.
        /// </summary>
        public int Worth => Kind switch
        {
            GrantKind.Skill => Amount / 5,
            GrantKind.Attribute => Amount * 2,
            GrantKind.Focus => Amount,
            GrantKind.Trait => Amount * 2,
            GrantKind.Gold => Amount / 500,
            GrantKind.Troops => Amount / 5,
            GrantKind.Relation => Amount / 10,
            _ => 0
        };
    }

    public sealed record StoryAnswer(string Id, string Title, string Prose, IReadOnlyList<StoryGrant> Grants)
    {
        public int Worth => Grants.Sum(g => g.Worth);
    }

    /// <summary>What a set of chosen answers adds up to, per kind and target.</summary>
    public static class StoryGrants
    {
        /// <summary>
        ///     Every grant of the answers summed per kind and target, each total held at or under
        ///     <paramref name="cap"/> for that kind and target, so the panel and the apply read one figure.
        /// </summary>
        public static IReadOnlyDictionary<(GrantKind Kind, string? Target), int> Sum(
            IEnumerable<StoryAnswer> answers, System.Func<GrantKind, string?, int> cap)
        {
            var totals = new Dictionary<(GrantKind, string?), int>();
            foreach (var grant in answers.SelectMany(a => a.Grants))
            {
                totals.TryGetValue((grant.Kind, grant.Target), out int was);
                totals[(grant.Kind, grant.Target)] = was + grant.Amount;
            }

            foreach (var key in totals.Keys.ToList())
                totals[key] = System.Math.Min(totals[key], cap(key.Item1, key.Item2));
            return totals;
        }

        /// <summary>The answers chosen, by id, in scene order; an id no longer in the catalog is skipped.</summary>
        public static IEnumerable<StoryAnswer> Chosen(IEnumerable<string> ids) =>
            ids.Select(id => StoryCatalog.All.SelectMany(s => s.Answers).FirstOrDefault(a => a.Id == id))
                .Where(a => a != null)!;
    }

    /// <summary>A scene of the Story Start. <see cref="ForStartTypes"/> holds StartType values as ints; empty means every start.</summary>
    public sealed record StoryScene(string Id, string Title, string Prompt, IReadOnlyList<StoryAnswer> Answers, IReadOnlyList<int> ForStartTypes, bool Sea = false);
}
