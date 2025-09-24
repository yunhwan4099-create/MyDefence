using UnityEngine;

namespace Property
{
    public class student
    {
        //필드
        private string Name;
        private string Address;
        private string Age;

        //속성
       /* public string name
        {
            get { return name; }
            set { name = value; }
        }*/
       public string name
        {
            get => name;
            set => name = value;
        }

        //자동속성
        public int age { get; set; }
        

        public int Number { get; set; } = 1; //자동속성은 선언과 동시에 속성 초기화 가능
        
        //메서드를 이용하여 adderss 읽기, 쓰기
        public void SetAddress(string _address)
        {
            this.Address = _address;
                
        }
        public string GetAddress()
        { 
            return this.Address;
        }
    }
}
