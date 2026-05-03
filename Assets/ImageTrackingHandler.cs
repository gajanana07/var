using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections;

public class ImageTrackingHandler : MonoBehaviour
{
    public GameObject rabbitPrefab;
    public GameObject foxPrefab;
    public GameObject tigerPrefab;

    public AudioClip rabbitAudio;
    public AudioClip foxAudio;
    public AudioClip tigerAudio;

    public GameObject uiCanvas;
    public GameObject scanText;
    public GameObject moralText;

    private ARTrackedImageManager manager;

    private GameObject currentObject;
    private AudioSource audioSource;
    private AudioClip currentClip;

    void Awake()
    {
        manager = GetComponent<ARTrackedImageManager>();
    }

    void OnEnable()
    {
        manager.trackablesChanged.AddListener(OnChanged);
    }

    void OnDisable()
    {
        manager.trackablesChanged.RemoveListener(OnChanged);
    }

    void Start()
    {
        if (scanText != null) scanText.SetActive(true);
        if (uiCanvas != null) uiCanvas.SetActive(false);
        if (moralText != null) moralText.SetActive(false);
    }

    void OnChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        // 🔥 IMPORTANT → handle ADDED
        foreach (var image in args.added)
        {
            Spawn(image);
        }

        // 🔥 handle UPDATED
        foreach (var image in args.updated)
        {
            if (image.trackingState == TrackingState.Tracking)
            {
                if (currentObject == null)
                    Spawn(image);
            }
            else
            {
                HideAll();
            }
        }

        foreach (var image in args.removed)
        {
            HideAll();
        }
    }

    void Spawn(ARTrackedImage image)
    {
        string name = image.referenceImage.name;
        Debug.Log("Detected: " + name);

        GameObject prefab = null;
        currentClip = null;

        if (name == "rabbitt")
        {
            prefab = rabbitPrefab;
            currentClip = rabbitAudio;
        }
        else if (name == "foxxx")
        {
            prefab = foxPrefab;
            currentClip = foxAudio;
        }
        else if (name == "tigerandcows")
        {
            prefab = tigerPrefab;
            currentClip = tigerAudio;
        }

        if (prefab == null) return;

        if (currentObject != null)
            Destroy(currentObject);

        currentObject = Instantiate(prefab, image.transform);
        currentObject.transform.localPosition = Vector3.zero;
        currentObject.transform.localRotation = Quaternion.identity;
        currentObject.transform.localScale = Vector3.one * 0.3f;

        audioSource = currentObject.GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = currentObject.AddComponent<AudioSource>();

        audioSource.clip = currentClip;
        audioSource.playOnAwake = false;

        // UI updates
        if (scanText != null) scanText.SetActive(false);
        if (uiCanvas != null) uiCanvas.SetActive(true);
        if (moralText != null) moralText.SetActive(false);
    }

    public void PlayAudio()
    {
        if (audioSource != null && audioSource.clip != null)
        {
            audioSource.Stop();
            audioSource.Play();

            StartCoroutine(ShowMoralAfterAudio());
        }
    }

    IEnumerator ShowMoralAfterAudio()
    {
        yield return new WaitForSeconds(audioSource.clip.length);

        if (moralText != null)
            moralText.SetActive(true);
    }

    public GameObject GetCurrentObject()
    {
        return currentObject;
    }

    void HideAll()
    {
        if (audioSource != null)
            audioSource.Stop();

        if (currentObject != null)
        {
            Destroy(currentObject);
            currentObject = null;
        }

        if (uiCanvas != null) uiCanvas.SetActive(false);
        if (moralText != null) moralText.SetActive(false);
        if (scanText != null) scanText.SetActive(true);
    }
}