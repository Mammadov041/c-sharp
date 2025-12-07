namespace ReadOnly
{
    internal class ReadonlyAndConst
    {
        public int Age{ get; set; }

        // Const => Static
        // Compiler time deyer almalidir mutleq. Const deyere object uzerinden catmaq olmur.
        // Class -adindan catmaq olar. Define edile bilmez
        public const int Score = 15;


        // Const-deyer saxlayir. Run time- deye r ala bilir. Birdefe runtime zamani deyer ala biler
        // object uzerinden el catandir.
        public readonly int QanQrupu;
        

        public ReadonlyAndConst(int qanQrupu)
        {

            QanQrupu = qanQrupu;

        }

        public void SetQnQrupu()
        {
            //QanQrupu = 25;
        }

    }
}
