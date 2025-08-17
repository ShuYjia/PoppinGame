using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using System;

public class CameraControl : MonoBehaviour
{
    public CinemachineImpulseSource impulseSource;
    public VoidEventSO cameraShakeEvent;
    private CinemachineConfiner2D confiner2D;
    private void OnEnable()
    {
        cameraShakeEvent.OnEventRaised += OnCameraShakeEvent;
    }
    private void OnDisable()
    {
        cameraShakeEvent.OnEventRaised -= OnCameraShakeEvent;
    }
    private void Awake()
    {
        confiner2D=GetComponent<CinemachineConfiner2D>();
    }
    private void OnCameraShakeEvent()
    {
        impulseSource.GenerateImpulse();    }
    private void Start()
    {
        getNewCameraBounds();
    }
    private void getNewCameraBounds()
    {
        var obj = GameObject.FindGameObjectWithTag("Bounds");

        if (obj == null) 
            return;
        confiner2D.m_BoundingShape2D=obj.GetComponent<Collider2D>();
        confiner2D.InvalidateCache();
    }
}
