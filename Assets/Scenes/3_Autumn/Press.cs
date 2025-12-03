using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Minis;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UIElements;

public class Press : MonoBehaviour
{

    void OnDeviceChange(InputDevice device, InputDeviceChange change)
    {
        var midiDevice = device as Minis.MidiDevice;
        if (midiDevice == null) return;

        Debug.Log($"MIDI Device {change} ({device.description.product})");

        DisconnectAllDevices();
        ConnectAllDevices();
    }
    List<Minis.MidiDevice> _devices = new();

    void ConnectAllDevices()
    {
        foreach (var device in InputSystem.devices)
        {
            var midiDevice = device as Minis.MidiDevice;
            if (midiDevice == null) continue;

            midiDevice.onWillControlChange += OnWillControlChange;

            _devices.Add(midiDevice);
        }
    }
    void DisconnectAllDevices()
    {
        foreach (var midiDevice in _devices)
        {
            midiDevice.onWillControlChange -= OnWillControlChange;
        }
        _devices.Clear();
    }


    [SerializeField] private GameObject wineParticle, dustParticle;
    bool isBacking = false;
    // Start is called before the first frame update
    void Start()
    {
        InputSystem.onDeviceChange += OnDeviceChange;
        ConnectAllDevices();
    }

    void OnWillControlChange(Minis.MidiValueControl cc, float value)
    {
        if(cc.controlNumber == 64 && value > 0)
        {
            down();
        }
    }
     /* => Debug.Log($"Ch.{cc.channel,-2} " +
                $"CC ({cc.controlNumber:000}) {value * 100,3:0}%");*/
    public void down()
    {
        if(!isBacking && GameManager.Instance.isOn)
        {
            isBacking = true;
            transform.DOMoveY(0f, 0.2f)
                .SetEase(Ease.InSine)
                .OnComplete(() => {
                    Instantiate(dustParticle, transform.position + 2 * Vector3.down, Quaternion.Euler(-90, 0, 0));
                    transform.DOMoveY(10f, 1f)
                        .OnComplete(() =>
                        {
                            isBacking = false;
                        });
                    
                });
        }
    }
    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.D) && !isBacking && GameManager.Instance.isOn)
        {
            isBacking = true;
            transform.DOMoveY(0f, 0.2f)
                .SetEase(Ease.InSine)
                .OnComplete(() => {
                    Instantiate(dustParticle, transform.position + 2 * Vector3.down, Quaternion.Euler(-90, 0, 0));
                    transform.DOMoveY(10f, 1f)
                        .OnComplete(() =>
                        {
                            isBacking = false;
                        });
                    
                });
        }
    }
    void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.tag == "grape")
        {
            Debug.Log("HIT");
            Destroy(other.gameObject);
            Instantiate(wineParticle, transform.position + 5 * Vector3.down, transform.rotation);
            GameManager.Instance.grapeSuccess++;
        }
        
    }
}