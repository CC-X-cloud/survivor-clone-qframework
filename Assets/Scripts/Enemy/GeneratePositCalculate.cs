using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace WebProject
{
    public class GeneratePositCalculate
    {
    //这个项目如果扩大可以向上在抽象成计算接口，用来扩展不同的计算方法。
        Camera camera;
        public GeneratePositCalculate (Camera camera)
        {
            this.camera = camera;
        }
        public Vector3 AroundGenerate()
            {
                float halfHeight = camera.orthographicSize;
                float halfWidth = halfHeight * camera.aspect;

                float radius = Mathf.Sqrt(halfWidth * halfWidth + halfHeight * halfHeight) + 1.0f;

                float RandomAngle = Random.Range(0f, 360f);

                float x = radius * Mathf.Cos(RandomAngle * Mathf.Deg2Rad);
                float y = radius * Mathf.Sin(RandomAngle * Mathf.Deg2Rad);

                Vector3 spawnPosition = new Vector3(camera.transform.position.x + x, camera.transform.position.y + y, 0f); // CORE-LOOP: spawn around the current camera, not the world origin.
                return spawnPosition;
            }
    }

}
