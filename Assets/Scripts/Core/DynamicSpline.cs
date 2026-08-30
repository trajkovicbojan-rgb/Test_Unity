using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Splines;

[ExecuteAlways]
[DisallowMultipleComponent]
[RequireComponent(typeof(SplineContainer))]
[AddComponentMenu("Core/My Dynamic Spline")]
public class DynamicSpline : MonoBehaviour
{
    [SerializeField] private Transform source;
    [SerializeField] private Transform destination;
    [SerializeField] private bool pinRotation = true;
    [SerializeField] private TangentMode newPointTangentMode = TangentMode.AutoSmooth;
    
    [SerializeField] [Min(0)] private int insertAfterKnotIndex;

    private SplineContainer _container;

    public Transform Source
    {
        get => source;
        set => source = value;
    }

    public Transform Destination
    {
        get => destination;
        set => destination = value;
    }

    public SplineContainer Container
    {
        get
        {
            if (!_container)
                _container = GetComponent<SplineContainer>();
            return _container;
        }
    }

    public Spline Spline => Container != null ? Container.Spline : null;

    public int PointCount => Spline != null ? Spline.Count : 0;

    private void OnEnable()
    {
        EnsureEndpoints();
        PinEndpoints();
    }

    private void Update()
    {
        PinEndpoints();
    }

    private void OnValidate()
    {
        EnsureEndpoints();
        PinEndpoints();
    }

    public Vector3 EvaluatePosition(float t)
    {
        if (Container == null || Spline == null || Spline.Count < 2)
            return transform.position;

        return Container.EvaluatePosition(Mathf.Clamp01(t));
    }

    public bool Evaluate(float t, out Vector3 position, out Vector3 tangent, out Vector3 up)
    {
        position = transform.position;
        tangent = transform.forward;
        up = transform.up;

        if (Container == null || Spline == null || Spline.Count < 2)
            return false;

        if (!Container.Evaluate(Mathf.Clamp01(t), out float3 pos, out float3 tan, out float3 upVec))
            return false;

        position = pos;
        tangent = tan;
        up = upVec;
        return true;
    }

    public float GetLength()
    {
        if (Spline == null || Spline.Count < 2)
            return 0f;

        return SplineUtility.CalculateLength(Spline, (float4x4)(Matrix4x4)transform.localToWorldMatrix);
    }

    [ContextMenu("Add Point In Middle")]
    public int AddPointInMiddle()
    {
        return AddPointAtNormalizedT(0.5f);
    }

    public int AddPointAtNormalizedT(float t)
    {
        EnsureEndpoints();
        Spline spline = Spline;
        if (spline == null || spline.Count < 2)
            return -1;

        t = Mathf.Clamp01(t);
        if (t <= 0.001f || t >= 0.999f)
            t = 0.5f;

        RecordUndo("Add Spline Point");

        int curveIndex = spline.SplineToCurveT(t, out _);
        curveIndex = Mathf.Clamp(curveIndex, 0, spline.Count - 2);

        float3 localPosition = transform.InverseTransformPoint(Container.EvaluatePosition(t));
        int insertIndex = curveIndex + 1;
        spline.Insert(insertIndex, localPosition, newPointTangentMode);
        PinEndpoints();
        return insertIndex;
    }

    [ContextMenu("Add Point After Insert Index")]
    public int AddPointAfterInsertIndex()
    {
        return AddPointAfter(insertAfterKnotIndex);
    }

    public int AddPointAfter(int knotIndex)
    {
        EnsureEndpoints();
        Spline spline = Spline;
        if (spline == null)
            return -1;

        if (knotIndex < 0 || knotIndex >= spline.Count - 1)
            return -1;

        RecordUndo("Add Spline Point");

        float3 mid = (spline[knotIndex].Position + spline[knotIndex + 1].Position) * 0.5f;
        int insertIndex = knotIndex + 1;
        spline.Insert(insertIndex, mid, newPointTangentMode);
        PinEndpoints();
        return insertIndex;
    }

    public int AddPointAtWorldPosition(Vector3 worldPosition)
    {
        EnsureEndpoints();
        Spline spline = Spline;
        if (spline == null || spline.Count < 2)
            return -1;

        RecordUndo("Add Spline Point");

        float3 localPosition = transform.InverseTransformPoint(worldPosition);
        SplineUtility.GetNearestPoint(spline, localPosition, out _, out float t);
        t = Mathf.Clamp(t, 0.05f, 0.95f);

        int curveIndex = spline.SplineToCurveT(t, out _);
        curveIndex = Mathf.Clamp(curveIndex, 0, spline.Count - 2);

        int insertIndex = curveIndex + 1;
        spline.Insert(insertIndex, localPosition, newPointTangentMode);
        PinEndpoints();
        return insertIndex;
    }

    public bool RemovePoint(int knotIndex)
    {
        Spline spline = Spline;
        if (spline == null)
            return false;

        if (knotIndex <= 0 || knotIndex >= spline.Count - 1)
            return false;

        RecordUndo("Remove Spline Point");
        spline.RemoveAt(knotIndex);
        PinEndpoints();
        return true;
    }

    [ContextMenu("Remove Last Middle Point")]
    public bool RemoveLastMiddlePoint()
    {
        Spline spline = Spline;
        if (spline == null || spline.Count <= 2)
            return false;

        return RemovePoint(spline.Count - 2);
    }

    [ContextMenu("Clear Middle Points")]
    public void ClearMiddlePoints()
    {
        EnsureEndpoints();
        Spline spline = Spline;
        if (spline == null)
            return;

        RecordUndo("Clear Middle Spline Points");
        while (spline.Count > 2)
            spline.RemoveAt(1);

        PinEndpoints();
    }

    public void EnsureEndpoints()
    {
        Spline spline = Spline;
        if (spline == null)
            return;

        spline.Closed = false;

        if (spline.Count == 0)
        {
            spline.Add(LocalPoint(source, Vector3.zero), TangentMode.AutoSmooth);
            spline.Add(LocalPoint(destination, Vector3.forward), TangentMode.AutoSmooth);
            return;
        }

        if (spline.Count == 1)
            spline.Add(LocalPoint(destination, Vector3.forward), TangentMode.AutoSmooth);
    }

    public void PinEndpoints()
    {
        Spline spline = Spline;
        if (spline == null || spline.Count < 2)
            return;

        spline.Closed = false;
        PinKnot(0, source);
        PinKnot(spline.Count - 1, destination);
    }

    private void PinKnot(int index, Transform target)
    {
        if (!target)
            return;

        Spline spline = Spline;
        BezierKnot knot = spline[index];
        knot.Position = transform.InverseTransformPoint(target.position);

        if (pinRotation)
            knot.Rotation = Quaternion.Inverse(transform.rotation) * target.rotation;

        spline.SetKnot(index, knot);
    }

    private float3 LocalPoint(Transform target, Vector3 fallbackLocal)
    {
        if (!target)
            return fallbackLocal;

        return transform.InverseTransformPoint(target.position);
    }

    private void RecordUndo(string action)
    {
#if UNITY_EDITOR
        if (Container)
            UnityEditor.Undo.RecordObject(Container, action);
        UnityEditor.Undo.RecordObject(this, action);
#endif
    }
}
