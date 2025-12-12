using UnityEngine;


namespace Test
{
    /// <summary>
    /// 카메라의 중심에 주인공을 고정
    /// </summary>
    public class CameraMove : MonoBehaviour
    {
        #region Variablees

        //카메라
        public Camera camera;


        //카메라 고정할 캐릭터
        public GameObject character;

        //카메라 이동 속도
        public float moveSpeed = 2f;
        //카메라 높이 고정 // 캐릭터로부터의 거리
        public float cameraDistance = 4f;
        public float cameraHeight = 5f;

        public float cameradirection = 10f;

        private Vector3 toFix;

        //마우스 위치 경계 변수  - 필요할까? 일단 패스
        //public float border = 10f;
        #endregion

        #region Unity Event Method
        private void Update()
        {
            //Vector3 toFix = new Vector3(0, cameraHeight, cameraDistance);
            //transform.position = character.transform.position + toFix;

            transform.position = character.transform.position - (character.transform.forward * cameraDistance) + (Vector3.up * cameraHeight);
            transform.LookAt(character.transform.position);
           
            transform.rotation = Quaternion.Euler(40, 55, 0);
           
        }

        #endregion

        #region Custom Method

        #endregion

    }
}