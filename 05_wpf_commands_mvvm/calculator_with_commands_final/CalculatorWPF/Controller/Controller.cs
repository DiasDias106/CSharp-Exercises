using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace CalculatorWPF.Controller
{
    internal class Controller : UIElement
    {
        public Exe exenum { get; set; }
        public Exe exeopera { get; set; }

        public bool operatorPressed;

        public Byte currentOperation;

        float number, ans;

        public Controller()
        {
            this.exenum = new Exe(Exenum, canExenum);
            this.exeopera = new Exe(Exeopera, canExeopera);
        }

        MainWindow main = (MainWindow)App.Current.MainWindow;


        public void Exeopera(Object parameter)
        {
            string target = parameter.ToString();
            switch(target) {
                case "+":
                    if(operatorPressed == true)
                    {
                        currentOperation = 1;
                    }
                    else
                    {
                        if (main.txtInput.Text != "")
                        {
                            calculate(currentOperation);
                        }
                        number = float.Parse(main.txtInput.Text);
                        main.txtDisplay.Text = main.txtInput.Text + "+";
                        main.txtInput.Clear();
                        main.txtInput.Focus();
                        operatorPressed = true;
                        currentOperation = 1;
                    }
                    break;
                case "-":
                    if (operatorPressed == true)
                    {
                        currentOperation = 2;
                        ReplaceSign(currentOperation);
                    }
                    else
                    {
                        if (main.txtInput.Text != "")
                        {
                            calculate(currentOperation);
                        }

                        main.txtDisplay.Text = main.txtInput.Text + "-";
                        if (main.txtInput.Text != "")
                        {
                            number = float.Parse(main.txtInput.Text);
                            main.txtInput.Clear();
                            main.txtInput.Focus();
                            currentOperation = 2;
                            operatorPressed = true;
                        }
                    }
                    break;
                case "x":
                    if (operatorPressed == true)
                    {
                        currentOperation = 3;
                        ReplaceSign(currentOperation);
                    }
                    else
                    {
                        if (main.txtInput.Text != "")
                        {
                            calculate(currentOperation);
                        }
                        main.txtDisplay.Text = main.txtInput.Text + "*";
                        number = float.Parse(main.txtInput.Text);
                        main.txtInput.Clear();
                        main.txtInput.Focus();
                        operatorPressed = true;
                        currentOperation = 3;

                    }
                    break;
                case "/":
                    if (operatorPressed == true)
                    {
                        currentOperation = 4;
                        ReplaceSign(currentOperation);
                    }
                    else
                    {
                        if (main.txtInput.Text != "")
                        {
                            calculate(currentOperation);
                        }
                        main.txtDisplay.Text = main.txtInput.Text + "/";
                        number = float.Parse(main.txtInput.Text);
                        main.txtInput.Clear();
                        main.txtInput.Focus();
                        operatorPressed = true;
                        currentOperation = 4;

                    }
                    break;
                case "=":
                    calculate(currentOperation);
                    break;
            }
        }

        private void ReplaceSign(byte operationCode)
        {


            int spaces = main.txtDisplay.SelectionLength - 1;
            string text = main.txtDisplay.Text;
            main.txtDisplay.Clear();
            for (int pos = 0; pos < spaces; pos++)
            {
                main.txtDisplay.Text = main.txtDisplay.Text + text[pos];
            }
            switch (operationCode)
            {
                case 1:
                    main.txtDisplay.Text = main.txtDisplay.Text + "+";
                    break;
                case 2:
                    main.txtDisplay.Text = main.txtDisplay.Text + "-";
                    break;
                case 3:
                    main.txtDisplay.Text = main.txtDisplay.Text + "*";
                    break;
                case 4:
                    main.txtDisplay.Text = main.txtDisplay.Text + "/";
                    break;

            }

        }


        public void calculate(byte operationCode)
        {
            switch (operationCode)
            {

                case 1:
                    ans = number + float.Parse(main.txtInput.Text);
                    main.txtDisplay.Clear();
                    main.txtDisplay.Text = number.ToString() + "+" + float.Parse(main.txtInput.Text);
                    main.txtInput.Text = ans.ToString();
                    break;
                case 2:
                    ans = number - float.Parse(main.txtInput.Text);
                    main.txtDisplay.Clear();
                    main.txtDisplay.Text = number.ToString() + "-" + float.Parse(main.txtInput.Text);
                    main.txtInput.Text = ans.ToString();
                    break;
                case 3:
                    ans = number * float.Parse(main.txtInput.Text);
                    main.txtDisplay.Clear();
                    main.txtDisplay.Text = number.ToString() + "*" + float.Parse(main.txtInput.Text);
                    main.txtInput.Text = ans.ToString();
                    break;
                case 4:
                    ans = number / float.Parse(main.txtInput.Text);
                    main.txtDisplay.Clear();
                    main.txtDisplay.Text = number.ToString() + "/" + float.Parse(main.txtInput.Text);
                    main.txtInput.Text = ans.ToString();
                    break;

            }
        }

        public bool canExeopera(object obj)
        {
            return true;
        }


        public void Exenum(Object parameter)
        {
            string target = parameter.ToString();
            operatorPressed = false;
            switch (target)
            {
                case "1":
                    main.txtInput.Text = main.txtInput.Text.ToString() + "1";
                    break;
                case "2":
                    main.txtInput.Text = main.txtInput.Text.ToString() + "2";
                    break;
                case "3":
                    main.txtInput.Text = main.txtInput.Text.ToString() + "3";
                    break;
                case "4":
                    main.txtInput.Text = main.txtInput.Text.ToString() + "4";
                    break;
                case "5":
                    main.txtInput.Text = main.txtInput.Text.ToString() + "5";
                    break;
                case "6":
                    main.txtInput.Text = main.txtInput.Text.ToString() + "6";
                    break;
                case "7":
                    main.txtInput.Text = main.txtInput.Text.ToString() + "7";
                    break;
                case "8":
                    main.txtInput.Text = main.txtInput.Text.ToString() + "8";
                    break;
                case "9":
                    main.txtInput.Text = main.txtInput.Text.ToString() + "9";
                    break;
                case "0":
                    main.txtInput.Text = main.txtInput.Text.ToString() + "0";
                    break;

                default:
                    break;
            }
        }



        public bool canExenum(object obj)
        {
            return true;
        }


    }
}
