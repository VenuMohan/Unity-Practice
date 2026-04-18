using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using static UnityEngine.Rendering.VirtualTexturing.Debugging;

public class AddressablesInst : MonoBehaviour
{
    [SerializeField] AssetReferenceGameObject cubeObj;
    [SerializeField] AssetReferenceGameObject sphereObj;
    GameObject instancedCube;
    GameObject instancedSphere;
    AsyncOperationHandle<GameObject> cubeHandle;
    AsyncOperationHandle<GameObject> sphereHandle;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        #region CUBE
        if (Input.GetKeyUp(KeyCode.A))
        {
            if(!cubeHandle.IsValid())
            {
                cubeHandle = cubeObj.LoadAssetAsync<GameObject>();
                cubeHandle.Completed += OnCubeObjectLoaded;

            }
        }

        if(Input.GetKeyUp(KeyCode.D))
        {
            if(cubeHandle.IsValid())
            {
                // releases memory
                // asset still in place
                // releases asset ref
                Addressables.Release(cubeHandle);
                cubeHandle = default;
            }
        }

        if (Input.GetKeyUp(KeyCode.E))
        {
            if(instancedCube != null)
            {
                // deletes instance
                Destroy(instancedCube);
                instancedCube = null;
            }

        }

        #endregion

        #region SPHERE

        if(Input.GetKeyUp(KeyCode.Z))
        {
            sphereObj.InstantiateAsync().Completed += handle =>
            {
                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    instancedSphere = handle.Result;
                    Debug.Log("Instantiated sphere async");
                }

                else
                {
                    Debug.Log("async instantiation failed");
                }
            };


            //sphereHandle = sphereObj.InstantiateAsync();
            //if (sphereHandle.Status == AsyncOperationStatus.Succeeded)
            //{
            //    instancedSphere = sphereHandle.Result;
            //    Debug.Log("Instantiated sphere async");
            //}

        }

        if (Input.GetKeyUp(KeyCode.X))
        {
            if(instancedSphere != null)
            {
                sphereObj.ReleaseInstance(instancedSphere);
                instancedSphere = null;
            }
        }



        #endregion
    }

    void OnCubeObjectLoaded(AsyncOperationHandle<GameObject> handle)
    {
        // unsub to event
        cubeHandle.Completed -= OnCubeObjectLoaded;

        if(handle.Status == AsyncOperationStatus.Succeeded)
        {
            Debug.Log("Cube Asset loaded ");
            // inst cube obj
            // store cube ref
            // synchronous instantiation
            instancedCube = Instantiate(handle.Result);
        }

        else
        {
            Debug.Log("Asset not loaded ");
        }
    }
}
