using System.Collections.Generic;
using UnityEngine;

public class PlaceCollision : MonoBehaviour
{
    [SerializeField] private LayerMask forbiddenLayers;

    private Collider2D targetCollider;
    private Transform towerRoot;
    private readonly List<Collider2D> overlapResults = new List<Collider2D>();

    public bool IsBlocked { get; private set; }

    private void Awake()
    {
        CacheReferences();
    }

    private void OnEnable()
    {
        CacheReferences();
        IsBlocked = false;
    }

    private void Update()
    {
        CheckBlocked();
    }

    
    public bool CheckBlocked()
    {
        CacheReferences();

        if (targetCollider == null)
        {
            IsBlocked = false;
            return false;
        }

        Physics2D.SyncTransforms();

        LayerMask mask = GetEffectiveForbiddenLayers();
        if (mask.value == 0)
        {
            IsBlocked = false;
            return false;
        }

        ContactFilter2D filter = new ContactFilter2D();
        filter.SetLayerMask(mask);
        filter.useTriggers = true;

        overlapResults.Clear();
        int count = targetCollider.Overlap(filter, overlapResults);

        for (int i = 0; i < count; i++)
        {
            Collider2D other = overlapResults[i];
            if (other != null && !IsSelfCollider(other))
            {
                IsBlocked = true;
                return true;
            }
        }

        IsBlocked = false;
        return false;
    }

    private void CacheReferences()
    {
        if (targetCollider == null)
        {
            targetCollider = GetComponent<Collider2D>();
        }

        if (towerRoot == null)
        {
            towerRoot = ResolveTowerRoot();
        }
    }

    private Transform ResolveTowerRoot()
    {
        Transform current = transform;
        while (current != null)
        {
            if (current.CompareTag("Tower"))
            {
                return current;
            }

            if (current.parent != null && current.parent.CompareTag("TowerParrent"))
            {
                return current;
            }

            current = current.parent;
        }

        return transform.parent != null ? transform.parent : transform;
    }

    private bool IsSelfCollider(Collider2D other)
    {
        if (other == targetCollider)
        {
            return true;
        }

        return towerRoot != null && other.transform.IsChildOf(towerRoot);
    }

    private LayerMask GetEffectiveForbiddenLayers()
    {
        if (forbiddenLayers.value != 0)
        {
            return forbiddenLayers;
        }

        // Fallback to this placement radius's own layer when forbiddenLayers is left unset in the Inspector.
        if (gameObject.layer != 0)
        {
            return 1 << gameObject.layer;
        }

        return 0;
    }
}