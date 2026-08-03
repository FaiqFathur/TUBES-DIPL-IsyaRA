using System.Collections.Generic;


using UnityEngine;


using UnityEngine.XR.ARFoundation;


using UnityEngine.XR.ARSubsystems;





public class ARImageSpawner : MonoBehaviour


{


    [System.Serializable]


    public struct TrackedPrefab


    {


        public string imageName;


        public GameObject prefab;
        public float scaleMultiplier;


    }





    public List<TrackedPrefab> prefabsToSpawn;

    // Model discale relatif ke lebar kartu yang ke-detect (size kartu dalam meter).

    // Contoh: kartu 10cm (0.1m) + ratio 1.5 => model setinggi ~15cm di atas kartu.

    // Naikin => model makin gede, turunin => makin kecil.

    public float scaleRelativeToCard = 1.5f;

    public float heightOffset = 0.03f;
    private ARSignVideoPanel signVideoPanel;




    private ARTrackedImageManager trackedImageManager;





    // Cuma boleh ada 1 hewan aktif biar gak numpuk saat scan kartu lain.


    private GameObject spawnedObject;


    private string spawnedImageName = null;


    private string lastAddedImageName = null;





    private string statusText = "Arahkan kamera ke gambar target...";





    void Awake()


    {


        trackedImageManager = GetComponent<ARTrackedImageManager>();


        if (trackedImageManager == null)
            trackedImageManager = FindObjectOfType<ARTrackedImageManager>();

        if (signVideoPanel == null)
            signVideoPanel = FindObjectOfType<ARSignVideoPanel>();


    }





    void OnEnable()


    {


        if (trackedImageManager == null)


            trackedImageManager = FindObjectOfType<ARTrackedImageManager>();





        if (trackedImageManager != null)


        {


            // Satu gambar bergerak saja cukup untuk mode scan kartu satu-per-satu.


            // Ini juga mengurangi kemungkinan object lama tetap kebaca dan numpuk.


            // 3 = biar kartu baru bisa ke-detect walau kartu lama masih keliatan di layar.
        // Spawner tetap cuma nampilin 1 model (yang terakhir ke-detect).
        trackedImageManager.requestedMaxNumberOfMovingImages = 3;


            trackedImageManager.trackablesChanged.RemoveListener(OnChanged);


            trackedImageManager.trackablesChanged.AddListener(OnChanged);


        }


    }





    void OnDisable()


    {


        if (trackedImageManager != null)


            trackedImageManager.trackablesChanged.RemoveListener(OnChanged);


    }





void Update()
    {
        if (trackedImageManager == null) return;
        ARTrackedImage bestTrackedImage = null;

        // Pass 1: cari kartu BARU (lastAddedImageName) — prioritas tertinggi
        if (!string.IsNullOrEmpty(lastAddedImageName))
        {
            foreach (var trackedImage in trackedImageManager.trackables)
            {
                if (trackedImage == null || trackedImage.referenceImage == null) continue;
                if (trackedImage.trackingState == TrackingState.None) continue;
                if (trackedImage.referenceImage.name == lastAddedImageName)
                {
                    bestTrackedImage = trackedImage;
                    break;
                }
            }
        }

        // Pass 2: cari hewan YANG LAGI TAMPIL (spawnedImageName)
        if (bestTrackedImage == null && !string.IsNullOrEmpty(spawnedImageName))
        {
            foreach (var trackedImage in trackedImageManager.trackables)
            {
                if (trackedImage == null || trackedImage.referenceImage == null) continue;
                if (trackedImage.trackingState == TrackingState.None) continue;
                if (trackedImage.referenceImage.name == spawnedImageName)
                {
                    bestTrackedImage = trackedImage;
                    break;
                }
            }
        }

        // Pass 3: fallback — kartu pertama yg ke-track
        if (bestTrackedImage == null)
        {
            foreach (var trackedImage in trackedImageManager.trackables)
            {
                if (trackedImage == null || trackedImage.referenceImage == null) continue;
                if (trackedImage.trackingState == TrackingState.None) continue;
                bestTrackedImage = trackedImage;
                break;
            }
        }

        if (bestTrackedImage != null)
            ShowOrUpdate(bestTrackedImage);
        else
            HideCurrentObject();
    }






    void OnGUI()


    {


        var style = new GUIStyle


        {


            fontSize = 26,


            normal = { textColor = Color.yellow },


            alignment = TextAnchor.UpperCenter


        };





        int trackCount = trackedImageManager != null ? trackedImageManager.trackables.count : 0;


        int libCount = (trackedImageManager != null && trackedImageManager.referenceLibrary != null) ? trackedImageManager.referenceLibrary.count : 0;


        string debugMsg = $"{statusText}\n[AR: {ARSession.state} | Library: {libCount} imgs | Detected: {trackCount}]";


        GUI.Label(new Rect(10, 40, Screen.width - 20, 120), debugMsg, style);


    }





    void OnChanged(ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs)
    {
        foreach (var trackedImage in eventArgs.added)
        {
            if (trackedImage != null && trackedImage.referenceImage != null)
                lastAddedImageName = trackedImage.referenceImage.name;
        }

        // Catat: spawn/posisi cuma ditangani Update() — kalau dua-duanya spawn,
        // kartu lama & baru adu tarik (spawn-destroy tiap frame = nge bug).

        foreach (var entry in eventArgs.removed)
        {
            if (entry.Value == null || entry.Value.referenceImage == null) continue;
            if (entry.Value.referenceImage.name == lastAddedImageName)
                lastAddedImageName = null;
            if (entry.Value.referenceImage.name == spawnedImageName)
                ClearCurrentObject();
        }
    }






    void ShowOrUpdate(ARTrackedImage trackedImage)


    {


        if (trackedImage == null || trackedImage.referenceImage == null) return;





        bool isVisible = trackedImage.trackingState == TrackingState.Tracking || trackedImage.trackingState == TrackingState.Limited;


        if (!isVisible)


        {


            if (trackedImage.referenceImage.name == spawnedImageName)


                HideCurrentObject();


            return;


        }





        string imgName = trackedImage.referenceImage.name;





        // Kalau scan kartu beda, hewan lama dihancurin dulu.


        if (spawnedObject == null || spawnedImageName != imgName)


        {


            SpawnNewObject(trackedImage);


        }


        else


        {


            UpdatePosition(trackedImage);


        }


    }





    void SpawnNewObject(ARTrackedImage trackedImage)


    {


        string imgName = trackedImage.referenceImage.name;


        GameObject prefabToSpawn = FindPrefab(imgName);





        if (prefabToSpawn == null)


        {


            ClearCurrentObject();


            statusText = "Terdeteksi: " + imgName + " (prefab tidak ditemukan!)";


            return;


        }





        ClearCurrentObject();





        Vector3 spawnPos = trackedImage.transform.position + Vector3.up * heightOffset;


        Quaternion spawnRot = GetLookAtCameraRotation(spawnPos);





        spawnedObject = Instantiate(prefabToSpawn, spawnPos, spawnRot);
        // Scale model relatif ke ukuran kartu (size dalam meter) biar proporsional & muat di layar.
        float cardSize = trackedImage.size.x > 0.001f ? trackedImage.size.x : 0.1f;
        float multiplier = FindPrefabScale(imgName);
        spawnedObject.transform.localScale = Vector3.one * (cardSize * scaleRelativeToCard * multiplier);
        spawnedImageName = imgName;



        if (signVideoPanel != null) signVideoPanel.PlaySignVideo(imgName);
        statusText = "MUNCUL: " + imgName;


    }





    GameObject FindPrefab(string imgName)


    {


        foreach (var tp in prefabsToSpawn)


        {


            if (string.Equals(tp.imageName, imgName, System.StringComparison.OrdinalIgnoreCase))
                return tp.prefab;


        }


        return null;


    }





    float FindPrefabScale(string imgName)


    {


        foreach (var tp in prefabsToSpawn)


        {


            if (string.Equals(tp.imageName, imgName, System.StringComparison.OrdinalIgnoreCase))
                return tp.scaleMultiplier > 0f ? tp.scaleMultiplier : 1f;


        }


        return 1f;


    }
    void UpdatePosition(ARTrackedImage trackedImage)


    {


        if (spawnedObject == null) return;





        spawnedObject.SetActive(true);


        spawnedObject.transform.position = trackedImage.transform.position + Vector3.up * heightOffset;


        spawnedObject.transform.rotation = GetLookAtCameraRotation(spawnedObject.transform.position);


    }





    Quaternion GetLookAtCameraRotation(Vector3 objectPosition)


    {


        if (Camera.main != null)


        {


            Vector3 dirToCamera = Camera.main.transform.position - objectPosition;


            dirToCamera.y = 0;


            if (dirToCamera != Vector3.zero)


                return Quaternion.LookRotation(dirToCamera);


        }





        return Quaternion.identity;


    }





    void HideCurrentObject()


    {


        if (spawnedObject != null)


            spawnedObject.SetActive(false);
            if (signVideoPanel != null) signVideoPanel.StopSignVideo();





        statusText = "Arahkan kamera ke gambar target...";


    }





    void ClearCurrentObject()


    {


        if (spawnedObject != null)


            Destroy(spawnedObject);
            if (signVideoPanel != null) signVideoPanel.StopSignVideo();





        spawnedObject = null;


        spawnedImageName = null;


        statusText = "Arahkan kamera ke gambar target...";


    }


}


