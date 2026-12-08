using UnityEngine;
using TMPro;
using System.Collections.Generic;
public class EncryptionController : MonoBehaviour
{
    //public TMPro.TMP_InputField Password = null;



    public void ENCRYPT()
    {
        //OldEncrypt();
        //CaesarEncrypt();
        CaesarEncryptNew();
    }



    public void CaesarEncrypt()
    {
        int NumberOfStepsToMove = int.Parse(Password.text);


        char[] textToManipulate = Input.text.ToCharArray();


        int counter = 0;
        while (counter < textToManipulate.Length)
        {
            //Här kommer vi byta ut varje bokstav

            char startBokstav = textToManipulate[counter];
            int PlatsAttFlyttaTill = Alphabet.IndexOf(startBokstav) + NumberOfStepsToMove;
            PlatsAttFlyttaTill = PlatsAttFlyttaTill % Alphabet.Length;
            textToManipulate[counter] = Alphabet[PlatsAttFlyttaTill];

            counter += 1;
        }
        Output.text = new string(textToManipulate);
    }



    public void CaesarEncryptBackwards()
    {
        int NumberOfStepsToMove = Mathf.Abs(int.Parse(Password.text));

        char[] textToManipulate = Input.text.ToCharArray();


        int counter = 0;
        while (counter < textToManipulate.Length)
        {
            //Här kommer vi byta ut varje bokstav

            char startBokstav = textToManipulate[counter];
            int PlatsAttFlyttaTill = Alphabet.IndexOf(startBokstav) - NumberOfStepsToMove;
            PlatsAttFlyttaTill = ((PlatsAttFlyttaTill % Alphabet.Length) + Alphabet.Length) % Alphabet.Length;
            textToManipulate[counter] = Alphabet[PlatsAttFlyttaTill];

            counter += 1;
        }
        Output.text = new string(textToManipulate);
    }


    public void OldEncrypt()
    {
        Output.text = Input.text + Password.text;
    }

    public void DECRYPT()
    {
        CaesarEncryptBackwards();
        //var b = int.Parse(Password.text);
        //var a = int.Parse(Input.text);

        //int number = a % b;
        //Output.text = number.ToString();

        //int[] ex = new int[number];
        //ex[0] = number;
    }


    public TMPro.TMP_InputField Input = null;
    public TMPro.TMP_InputField Password = null;
    public TMPro.TMP_InputField Output = null;
                     //01234...
    string Alphabet = "abcdefghijklmnopqrstuvwxyzåäö";

    public void CaesarEncryptNew()
    {
        
        // Hur många steg ska vi flytta oss
        int NumberOfStepsToMove = int.Parse(Password.text);
        //här tar vi fram text vi får ändra på
        char[] textToManipulate = Input.text.ToCharArray();

        // 3 "abcde" a->db->ec->fgh 
        int index = 0;
        while (index < textToManipulate.Length)
        {
            char startbokstav = textToManipulate[index];

            int position = Alphabet.IndexOf(startbokstav);

            int nyPosition = position + NumberOfStepsToMove;

            nyPosition = nyPosition % Alphabet.Length;

            textToManipulate[index] = Alphabet[nyPosition];

            index += 1;
        }

        Output.text = new string(textToManipulate);
    }
    //public void CaesarEncryptNew()
    //{
    //    Exempel hej = new Exempel();
    //}

    //public int[] ArrayOfNumbers = new int[0];
}

/*
 * OBJECT POOL
 * 
 ...[x][x][x][x][x][x][ ][ ]
 [x][x][x][x][x][x][ ][ ][ ]
 [x][x][x][x][int][float][float][bool][]
 [x][x][x][x][x][x][ ][ ][ ]
 [x][x][x][x][x][x][ ][ ][ ]...
*/
//public class ExempelStor
//{
//    Exempel hej = null;
//    int a = 0;
//}


//public class Exempel
//{
//    int[] ListOfNumbers = new int[10];

//    public void Foo()
//    {
//        int [] list = ListOfNumbers;
//        ListOfNumbers = new int[11];
//        for (int index = 0; index < list.Length; index++)
//        {
//            ListOfNumbers[index] = list [index];
//        }

//        List<int> listaNummer = new List<int>(10);
//        listaNummer.Add(1);
//    }

//    int a = 0;
//    float b = 0.0f;
//    bool c = false;
//}
