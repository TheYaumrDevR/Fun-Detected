using System.Collections.Generic;
using UnityEngine;

namespace Org.Ethasia.Fundetected.Technical
{
    public static class LabelStackLayout
    {
        private const float SPACING = 0.02f;
        private const float MAX_STACK_HEIGHT = 3.0f;

        /// Moves the label to the closest free spot so that it never overlaps with other labels. 
        /// It first stacks them and then when the stack is too high places them next to each other.
        /// The label must already be at its preferred position.
        public static void PlaceWithoutOverlap(GameObject label, IEnumerable<GameObject> otherLabels)
        {
            Rect preferred = CreateSmallestUprightRectangleEnclosingTheLabel(label);
            Rect free = FindFreeRect(preferred, CreateSmallestUprightEnclosingWorldRects(otherLabels));

            label.transform.position += (Vector3)(free.position - preferred.position);
        }

        private static Rect FindFreeRect(Rect preferred, List<Rect> occupied)
        {
            List<float> columns = CollectCandidateColumns(preferred, occupied);
            SortByDistanceRightSideFirst(columns, preferred.x);

            float highestAllowedTop = preferred.y + Mathf.Max(MAX_STACK_HEIGHT, preferred.height);

            foreach (float x in columns)
            {
                Rect columnBottom = new Rect(x, preferred.y, preferred.width, preferred.height);

                if (TryClimbToFreeSpot(columnBottom, occupied, highestAllowedTop, out Rect free))
                {
                    return free;
                }
            }

            return preferred;
        }

        private static List<float> CollectCandidateColumns(Rect preferred, List<Rect> occupied)
        {
            List<float> result = new List<float> { preferred.x };

            foreach (Rect other in occupied)
            {
                result.Add(other.xMax + SPACING);
                result.Add(other.xMin - SPACING - preferred.width);
            }

            return result;
        }

        private static void SortByDistanceRightSideFirst(List<float> columns, float preferredX)
        {
            columns.Sort((a, b) =>
            {
                int byDistance = Mathf.Abs(a - preferredX).CompareTo(Mathf.Abs(b - preferredX));
                return byDistance != 0 ? byDistance : b.CompareTo(a);
            });
        }

        private static bool TryClimbToFreeSpot(Rect candidate, List<Rect> occupied, float highestAllowedTop, out Rect free)
        {
            while (candidate.yMax <= highestAllowedTop)
            {
                int blocker = occupied.FindIndex(candidate.Overlaps);

                if (blocker < 0)
                {
                    free = candidate;
                    return true;
                }

                candidate.y = occupied[blocker].yMax + SPACING;
            }

            free = default;
            return false;
        }

        private static List<Rect> CreateSmallestUprightEnclosingWorldRects(IEnumerable<GameObject> labels)
        {
            List<Rect> result = new List<Rect>();

            foreach (GameObject label in labels)
            {
                result.Add(CreateSmallestUprightRectangleEnclosingTheLabel(label));
            }

            return result;
        }

        private static Rect CreateSmallestUprightRectangleEnclosingTheLabel(GameObject label)
        {
            Renderer[] renderers = label.GetComponentsInChildren<Renderer>();
            Bounds bounds = renderers[0].bounds;

            for (int i = 1; i < renderers.Length; i++)
            {
                bounds.Encapsulate(renderers[i].bounds);
            }

            return Rect.MinMaxRect(bounds.min.x, bounds.min.y, bounds.max.x, bounds.max.y);
        }
    }
}
