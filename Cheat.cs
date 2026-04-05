using System;
using TMPro;
using UnityEngine;

namespace Alba
{
    public class Cheat : MonoBehaviour
    {
        private const float JUMP_RATE = 1f;
        private float jumpRate = 0f;

        private const float CACHE_TTL = 1f;
        private float cacheTime = 0f;

        private bool cheatEnabled = true;

        private Camera camera;
        private AIActor[] entities;
        private Vector3 screenPosition;
        private CharacterMovement movement;

        public void Update()
        {
            movement = Singleton<DiscoverableManager>.Instance.GetDiscoverable<CharacterMovement>();
            screenPosition = camera.WorldToScreenPoint(movement.transform.position);

            entities = FindObjectsOfType<AIActor>();
            camera = Camera.main;

            /*
            if (Input.GetKeyDown(KeyCode.Space) && Time.time > jumpRate)
            {
                var closest = entities[10];
                movement.Teleport(closest.transform);
                jumpRate = Time.time + JUMP_RATE;
            }
            */
        }

        public float distance = 8.0f;

        public void OnGUI()
        {
            distance = GUI.HorizontalSlider(new Rect(25, 25, 100, 30), distance, 10.0F, 100.0F);

            Render.DrawString(screenPosition, "Player", Color.blue);

            foreach (var player in entities)
            {
                var position = player.transform.position;
                var delta = Vector3.Distance(position, movement.transform.position); 

                if (delta <= distance) 
                {
                    Vector3 feet = new Vector3(position.x, position.y - 2f, position.z);
                    Vector3 head = new Vector3(position.x, position.y + 2f, position.z);
                
                    var w2sFeet = camera.WorldToScreenPoint(feet);
                    var w2sHead = camera.WorldToScreenPoint(head);

                    float height = Mathf.Abs(w2sHead.y - w2sFeet.y);

                    if (Render.IsOnScreen(w2sHead))
                    {
                        Render.CornerBox(new Vector2(w2sHead.x, Screen.height - w2sHead.y - 20f), height / 2f, height + 20f, 2f, Color.cyan, true);
                        var albaLocal = camera.WorldToScreenPoint(movement.transform.position);
                        Render.DrawLine(albaLocal, new Vector2(w2sHead.x, Screen.height - w2sHead.y - 20f), Color.cyan, 2);
                    }
                }
            }
        }
    }
}
