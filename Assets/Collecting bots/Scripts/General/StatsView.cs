using TMPro;
using UnityEngine;

public class StatsView : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _peonCount;
    [SerializeField] private TextMeshProUGUI _resourceCount;
    [SerializeField] private Hall _hall;
    [SerializeField] private PeonManager _peonManager;

    private void OnEnable()
    {
        _peonManager.PeonCountChanged += PeonCountText;
        _hall.Delivered += ResourceCountText;
    }

    private void OnDisable()
    {
        _peonManager.PeonCountChanged -= PeonCountText;
        _hall.Delivered -= ResourceCountText;
    }

    private void ResourceCountText(int count)
    {
        _resourceCount.text = "Собрано ресурсов " + count.ToString();
    }

    private void PeonCountText(int count)
    {
        _peonCount.text = "Чило батраков: " + count.ToString();
    }
}
