using UnityEngine;

// ضعه على جذر الأذرع (arms1).
// حرّك R_wrist_Goal / L_wrist_Goal وستتبعهما الذراع، وحرّك الـ Pole لتغيير اتجاه الكوع.
// يعمل في المحرر بدون Play، ويعمل أثناء اللعب أيضاً.
[ExecuteAlways]
[DefaultExecutionOrder(100)] // بعد GunVisual
public class FPArmsIK : MonoBehaviour
{
    [System.Serializable]
    public class Arm
    {
        public Transform upper, elbow, wrist, goal, pole;

        public void Find(Transform root, string side)
        {
            var all = root.GetComponentsInChildren<Transform>(true);
            foreach (var t in all)
            {
                if (t.name == side + "_arm") upper = t;
                else if (t.name == side + "_elbow") elbow = t;
                else if (t.name == side + "_wrist") wrist = t;
                else if (t.name == side + "_wrist_Goal") goal = t;
                else if (t.name == side + "_arm_Pole") pole = t;
            }
        }

        public bool Ready => upper && elbow && wrist && goal && pole;

        public void MatchGoal()
        {
            if (Ready) goal.SetPositionAndRotation(wrist.position, wrist.rotation);
        }

        public void Solve()
        {
            if (!Ready) return;

            Vector3 a = upper.position;
            float l1 = Vector3.Distance(a, elbow.position);
            float l2 = Vector3.Distance(elbow.position, wrist.position);
            if (l1 < 1e-5f || l2 < 1e-5f) return;

            Vector3 toGoal = goal.position - a;
            if (toGoal.sqrMagnitude < 1e-10f) return;

            Vector3 dir = toGoal.normalized;
            float d = Mathf.Clamp(toGoal.magnitude,
                                  Mathf.Abs(l1 - l2) + 1e-4f, (l1 + l2) * 0.999f);

            Vector3 bend = Vector3.ProjectOnPlane(pole.position - a, dir);
            if (bend.sqrMagnitude < 1e-10f)
                bend = Vector3.ProjectOnPlane(elbow.position - a, dir);
            bend.Normalize();

            float cos = Mathf.Clamp((l1 * l1 + d * d - l2 * l2) / (2f * l1 * d), -1f, 1f);
            float sin = Mathf.Sqrt(1f - cos * cos);
            Vector3 elbowTarget = a + (dir * cos + bend * sin) * l1;

            upper.rotation = Quaternion.FromToRotation(elbow.position - a, elbowTarget - a)
                             * upper.rotation;
            elbow.rotation = Quaternion.FromToRotation(wrist.position - elbow.position,
                                                       a + dir * d - elbow.position)
                             * elbow.rotation;
            wrist.rotation = goal.rotation;
        }
    }

    public Arm right = new Arm();
    public Arm left = new Arm();

    // حتى لا تقفز اليد قبل أن نطابق الأهداف مع وضعها الحالي
    [SerializeField, HideInInspector] bool initialized;

    [ContextMenu("Setup (Find Bones + Match Goals)")]
    void Setup()
    {
        right.Find(transform, "R");
        left.Find(transform, "L");
        right.MatchGoal();
        left.MatchGoal();
        initialized = right.Ready && left.Ready;

        if (!initialized)
            Debug.LogError("FPArmsIK: لم أجد كل العظام أو الأهداف تحت " + name, this);

        int layer = LayerMask.NameToLayer("Weapon");
        if (layer >= 0)
            foreach (var t in GetComponentsInChildren<Transform>(true))
                t.gameObject.layer = layer;

        foreach (var smr in GetComponentsInChildren<SkinnedMeshRenderer>(true))
            smr.updateWhenOffscreen = true;

#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }

    void LateUpdate()
    {
        if (!initialized) return;
        right.Solve();
        left.Solve();
    }
}