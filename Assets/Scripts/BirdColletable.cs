using Unity.Hierarchy.Editor;
using Unity.VisualScripting;
using UnityEngine;

public class BirdColletable : MonoBehaviour
{
    public string id;

    [Header("Som Coleta")]
    [SerializeField] private AudioClip somColeta;

    void OnTriggerEnter(Collider other)
    {
        bool ehPlayer = other.CompareTag("Player")
                        || other.GetComponentInParent<CharacterController>() != null;

        if (ehPlayer)

        if (somColeta != null)
            {
                AudioSource.PlayClipAtPoint(somColeta, transform.position);
            }

            GameManager.Instance.CapturarPassaro(this);
    }
}