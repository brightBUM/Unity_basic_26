using TMPro;
using Unity.GraphToolkit.Editor;
using UnityEngine;

namespace BrickBreaker
{
    public class Brick : MonoBehaviour
    {
        public int hitValue = 3;
        public TextMeshProUGUI valueText;
        private void Start()
        {
            valueText.text = hitValue.ToString();
            GameManager.Instance.brickCount++;
        }
        private void OnTriggerEnter2D(Collider2D collision)
        {
            hitValue--;
            GameManager.Instance.AddPoint();
            valueText.text = hitValue.ToString();
            if (hitValue<=0)
            {
                GameManager.Instance.brickCount--;
                GameManager.Instance.CheckLevelCondition();
                Destroy(gameObject);
            }
        }
       
    }
}
