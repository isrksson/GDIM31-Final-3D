using System.Collections.Generic;
using UnityEngine;

public class Katamari : MonoBehaviour
{
    [SerializeField] private AudioSource _equipAudioSource;
    [SerializeField] private AudioSource _bonkAudioSource;
    [SerializeField] private AudioSource _unequipAudioSource;
    [SerializeField] private float _radiusGrowAmount = 1.0f;
    [SerializeField] private SphereCollider _katamariCollider;
    [SerializeField] private Transform _sphereTransform;

    private List<Collectable> _katamariCollection;

    private void Start()
    {
        _katamariCollection = new List<Collectable>();
    }

    private void OnTriggerEnter(Collider otherCollider)
    {
        if(otherCollider.TryGetComponent<Collectable>(out Collectable collectable) && otherCollider.bounds.extents.magnitude <= _katamariCollider.bounds.extents.magnitude) {

            _sphereTransform.localScale += Vector3.one * _radiusGrowAmount;

            Physics.SyncTransforms();

            _katamariCollection.Add(collectable);

            SetSpherePosition();

            collectable.Collect(gameObject);

            if (collectable.TryGetComponent<NPC>(out NPC npc))
            {
                npc.PickUp();   
            }

            _equipAudioSource.Play();
        }
    }
    private void OnCollisionEnter (Collision collision)
    {
        if(collision.gameObject.tag.Equals("Obstacle") && _katamariCollection.Count > 0)
        {
            _sphereTransform.localScale -= Vector3.one * _radiusGrowAmount;
            SetSpherePosition();

            Physics.SyncTransforms();

            Collectable collectable = _katamariCollection[Random.Range(0, _katamariCollection.Count)];
            collectable.Drop(gameObject);

            _katamariCollection.Remove(collectable);

            _unequipAudioSource.Play();
        }
    }
    private void SetSpherePosition ()
    {
        _sphereTransform.position = transform.parent.position +
                transform.parent.up * _sphereTransform.lossyScale.x/2.0f +
                transform.parent.forward * (_sphereTransform.lossyScale.x/2.0f + 1.0f);

        foreach(Collectable collectable in _katamariCollection)
        {
            if(collectable != null)
            {
                collectable.transform.position = _sphereTransform.position;   
            }
            else
            {
                Debug.LogError("null item in katamari collectables list");
            }
        }
    }
}
