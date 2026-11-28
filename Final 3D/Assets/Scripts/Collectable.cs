using UnityEngine;

public enum Rarity
{
    Common,
    Uncommon,
    Rare
}

public class Collectable : MonoBehaviour
{
    [SerializeField] Rarity rarity;

    private Collider[] _colliders;
    private Rigidbody _rigidbody;
    private GameController _gameController;
    
    private void Start ()
    {
        GameObject gameControllerObject = GameObject.FindGameObjectWithTag("GameController");
        GameObject katamariObject = GameObject.FindGameObjectWithTag("Katamari");

        if(gameControllerObject != null && katamariObject != null)
        {
            _gameController = gameControllerObject.GetComponent<GameController>();
            _colliders = gameObject.GetComponents<Collider>();
            _rigidbody = gameObject.GetComponent<Rigidbody>();

        } else
        {
            Debug.LogError("No game controller script or katamari object found.");
        }

    }

    // You might want to add parameters to this method.
    public void Collect (GameObject katamari)
    {
        ToggleColliders();

        transform.SetParent(katamari.transform);
        //transform.localPosition = centerPosition;

        _rigidbody.isKinematic = true;

        _gameController.CollectItem(rarity);
    }

    public void Drop (GameObject katamari)
    {
        transform.SetParent(null);
        transform.position = katamari.transform.position + new Vector3(0, 2, 0);

        ToggleColliders();

        _rigidbody.isKinematic = false;

        _rigidbody.AddForce(Vector3.up * 7, ForceMode.Impulse);

        _gameController.RemoveItem(rarity);
        
    }

    private void ToggleColliders()
    {
        foreach (Collider collider in _colliders)
        {
            collider.enabled = !collider.enabled;
        }
    }
}