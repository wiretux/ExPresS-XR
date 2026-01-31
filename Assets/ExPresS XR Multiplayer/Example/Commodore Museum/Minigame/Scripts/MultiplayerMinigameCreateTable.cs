using UnityEngine;

namespace ExPresSXR.Multiplayer.Demo.MiniGame
{
    public class MultiplayerMinigameCreateTable : MonoBehaviour
    {
        public float radius = 5f;
        [SerializeField]
        private SpriteRenderer PartitionShader;

        public void RepartionTable(Color[] colors)
        {
            if (transform.childCount > 0)
            {
                ClearTable();
            }

            PartionTable(colors);
        }

        public void ClearTable()
        {
            if (PartitionShader == null)
            {
                return;
            }
            Material mat = PartitionShader.material;
            mat.SetInt("_ColorBufferSize", 0);
        }

        //Returns the segment in that the position is
        public int GetCurrentSegmentIndex(int parts, Vector3 position)
        {
            Vector3 localPostion = this.transform.InverseTransformPoint(position);
            float angle = Mathf.Atan2(localPostion.z, localPostion.x) * Mathf.Rad2Deg;

            angle = (angle < 0) ? angle + 360 : angle;

            float step = 360f / parts;
            return Mathf.FloorToInt(angle / step);
        }

        void PartionTable(Color[] colors)
        {
            if (PartitionShader == null)
            {
                return;
            }

            //Ensure the colors have alpha
            for (int i = 0; i < colors.Length; i++)
            {
                //Visual things (Could also be part of a shader)
                colors[i].a = 0.4f;
            }

            //Partition in the shader :D
            Material mat = PartitionShader.material;
            ComputeBuffer colorBuffer = new ComputeBuffer(
            colors.Length, sizeof(float) * 4);
            colorBuffer.SetData(colors);
            mat.SetBuffer("_ColorBuffer", colorBuffer);
            mat.SetInt("_ColorBufferSize", colors.Length);
        }

        public Vector3[] GetTablePartitionMiddles(int parts)
        {
            float steps = 360 / parts;

            Vector3[] spawnPoints = new Vector3[parts];

            for (int i = 0; i < parts; i++)
            {
                float angle1 = Mathf.Deg2Rad * (i * steps);
                float angle2 = Mathf.Deg2Rad * ((i + 1) * steps);

                //Add middle points (Spawn points)
                float angleMiddle = (angle1 + angle2) / 2;
                spawnPoints[i] = transform.TransformPoint(
                    Vector3.Lerp(AngleToPoint(angleMiddle), Vector3.zero, 0.5f));
            }

            return spawnPoints;
        }

        Vector3 AngleToPoint(float angle)
        {
            return new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * radius;
        }

    }
}