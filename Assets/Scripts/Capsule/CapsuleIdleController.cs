using FutuRIFT;
using UnityEngine;

public class CapsuleIdleController : MonoBehaviour
{
    [Header("UDP Connection")]
    public string ip = "127.0.0.1";
    public int udpPort = 6065;
    public bool enableCapsule = true;

    private FutuRIFTController _controller;
    private UdpSender _sender;

    private void Start()
    {
        if (!enableCapsule) return;

        // Подключаемся к эмулятору/капсуле
        _sender = new UdpSender(ip, udpPort);
        _controller = new FutuRIFTController(_sender);
        _sender.Connect();
        _controller.Start();
    }

    private void Update()
    {
        if (enableCapsule && _controller != null)
        {
            // Принудительно держим капсулу в нуле
            _controller.Pitch = 0f;
            _controller.Roll = 0f;
        }
    }

    private void OnDestroy()
    {
        // Когда меню закрывается, отключаемся
        if (_controller != null) _controller.Stop();
        if (_sender != null) _sender.Disconnect();
    }
}