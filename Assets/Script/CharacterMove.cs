using UnityEngine;

namespace Test
{ 
    /// <summary>
    /// 캐릭터 움직임 구현
    /// </summary>
    public class CharacterMove : MonoBehaviour
    {
        #region Variables
        public GameObject character;
        public float moveSpeed = 10f;
        #endregion

        #region Unity Event Method
        private void Update()
        {
            //w(arrow)키를 입력하면 앞으로 이동
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            {
                this.transform.Translate(Vector3.forward * Time.deltaTime * moveSpeed, Space.Self);
            }

            //s키를 입력하면 뒤로 이동
            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            {
                this.transform.Translate(Vector3.back * Time.deltaTime * moveSpeed, Space.Self);
            }

            //a키를 입력하면 왼쪽으로 이동
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            {
                this.transform.Translate(Vector3.left * Time.deltaTime * moveSpeed, Space.Self);
            }

            //f키를 입력하면 오른쪽으로 이동
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            {
                this.transform.Translate(Vector3.right * Time.deltaTime * moveSpeed, Space.Self);
            }

        }
        #endregion

        #region Custom Method
        #endregion
    }
}