using Alteruna;
using UnityEngine;

namespace Script.Target
{
    public class TargetColor : AttributesSync
    {
        [SynchronizableField]public Color _color;
        public Renderer targetRenderer;

        // Update is called once per frame
        void Update()
        {
            targetRenderer.material.color = _color;
        }

        public void ChangeColor()
        {
            Debug.Log("Changed Color");
            _color = Random.ColorHSV();
        }
    }
}
