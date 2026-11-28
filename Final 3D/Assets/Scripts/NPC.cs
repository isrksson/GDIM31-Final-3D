using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AI;

public class NPC : MonoBehaviour
{
    [SerializeField] private float _interactDistance = 5.0f;
    [SerializeField] private float _runDistance = 5.0f;
    [SerializeField] private Animator _animator;
    [SerializeField] private NavMeshAgent _navAgent;
    [SerializeField] private GameObject _explosionVFX;

    private Transform _playerTransform;
    private bool _wasCaptured;

    private void Start()
    {
        _playerTransform = GameObject.FindWithTag("Player").transform;
        _wasCaptured = false;
        _explosionVFX.SetActive(false);
    }

    private void Update()
    {
        if (Vector3.Distance(transform.position, _playerTransform.position) <= _interactDistance)
        {
            _navAgent.SetDestination(GetPositionAwayFromPlayer());
        }

        _animator.SetBool("running", _navAgent.velocity.magnitude > 0.0f);
    }

    private Vector3 GetPositionAwayFromPlayer()
    {
        Vector3 awayFromPlayer = transform.position +
            (transform.position - _playerTransform.position).normalized * _runDistance;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(awayFromPlayer, out hit, 1.0f, NavMesh.AllAreas))
        {
            return hit.position;
        }
        return transform.position;
    }
    
    public void PickUp ()
    {
        _wasCaptured = true;
        _navAgent.enabled = false;
        enabled = false;
        _animator.SetBool("trapped", true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_wasCaptured && other.CompareTag("Ground")) HandleExplosion();
    }

    private void HandleExplosion()
    {
        _explosionVFX.transform.SetParent(null);
        _explosionVFX.SetActive(true);
        Destroy(gameObject);
    }
}
