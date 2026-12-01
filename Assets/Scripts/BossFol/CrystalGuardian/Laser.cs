using Managers;
using UnityEngine;

namespace BossFol.CrystalGuardian
{
    public class Laser : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer beam;
        [SerializeField] private BoxCollider2D hitBox;

        private float _maxLength = 25.0f;
        private float _telegraphWidth = 0.1f;
        private float _damageWidth = 0.6f;

        private Transform _tr;
        private Vector2 _dir;
        private float _length;
        
        private ContactFilter2D _filter;
        private readonly RaycastHit2D[] _hits = new RaycastHit2D[1]; 
            
        private void Awake()
        {
            _tr = transform;
            _filter = new ContactFilter2D
            {
                useTriggers = false,
                useLayerMask = true,
                layerMask = LayerManager.GroundLayer
            };
            Hide();
        }

        public void Aim(Vector2 dir)
        {
            _dir = dir;
            
            float flip = Mathf.Sign(_tr.lossyScale.x);
            float angle = Mathf.Atan2(dir.y, dir.x * flip) * Mathf.Rad2Deg;
            _tr.localRotation = Quaternion.Euler(0f, 0f, angle);
            
            int n = Physics2D.Raycast(_tr.position, dir, _filter, _hits, _maxLength);
            _length = n > 0 ? _hits[0].distance : _maxLength;

            beam.size = new Vector2(_length, _telegraphWidth);
            beam.enabled = true;
            
        }

        public void Fire()
        {
            beam.size = new Vector2(_length, _damageWidth);
            
            hitBox.size = new Vector2(_length, _damageWidth);
            hitBox.offset = new Vector2(_length * 0.5f, 0.0f);
            hitBox.enabled = true;
        }

        public void Hide()
        {
            beam.enabled = false;
            hitBox.enabled = false;
        }
    }
}
