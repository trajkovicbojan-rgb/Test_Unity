using System.Collections;
using UnityEngine;
using UnityEngine.Splines;

public class CardFlier : MonoBehaviour
{
    [SerializeField] private CardDeck sourceDeck;
    [SerializeField] private CardDeck destinationDeck;
    [SerializeField] private SplineContainer path;

    [SerializeField] [Min(0.01f)] private float interval = 1f;

    [SerializeField] private bool playOnStart = true;

    private Coroutine _flyRoutine;

    private void Start()
    {
        if (playOnStart)
            StartFlying();
    }

    public void StartFlying()
    {
        if (_flyRoutine != null)
            StopCoroutine(_flyRoutine);

        _flyRoutine = StartCoroutine(FlyCardsRoutine());
    }

    public void StopFlying()
    {
        if (_flyRoutine == null)
            return;

        StopCoroutine(_flyRoutine);
        _flyRoutine = null;
    }

    private IEnumerator FlyCardsRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(interval);

        if (sourceDeck && sourceDeck.SpawnedCards.Count == 0)
            yield return null;

        while (sourceDeck && sourceDeck.SpawnedCards.Count > 0)
        {
            yield return wait;
            Card card = sourceDeck.SpawnedCards[sourceDeck.SpawnedCards.Count - 1];

            SplineAnimate splineAnimate = card.GetComponent<SplineAnimate>();

            if (!path)
            {
                Debug.LogError("Missing path reference");
                break;
            }

            if (splineAnimate && path)
            {
                sourceDeck.RemoveCard(card);
                splineAnimate.Container = path;
                splineAnimate.Play();

                card.GetComponent<SpriteRenderer>().sortingOrder = sourceDeck.SpawnedCards.Count + destinationDeck.SpawnedCards.Count;

                System.Action onComplete = null;
                onComplete = () =>
                {
                    destinationDeck.AddCard(card);
                    splineAnimate.Completed -= onComplete;
                };
                splineAnimate.Completed += onComplete;
            }
            else
            {
                Debug.LogError("Missing spline animate on the card prefab");
                break;
            }
        }
        _flyRoutine = null;
    }
}
