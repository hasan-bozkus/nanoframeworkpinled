using System;
using System.Device.Gpio;
using System.Diagnostics;
using System.Threading;

namespace nanoframeworkprocess
{
    public class Program
    {
        private static GpioController _gpioController;

        public static void Main()
        {
            _gpioController = new GpioController();

            GpioPin pinLed = _gpioController.OpenPin(PinNumber('A', 5), PinMode.Output);

            pinLed.Write(PinValue.Low);

            while (true)
            {
                pinLed.Toggle();
                Thread.Sleep(125);
                pinLed.Toggle();
                Thread.Sleep(125);
                pinLed.Toggle();
                Thread.Sleep(125);
                pinLed.Toggle();
                Thread.Sleep(525);
            }

            //sanal cihaz kullanılıyor ise henüz bu led pinler üzerine bir destek bulunmamaktadır. Bu nedenle pinLed değişkeni sonuç olarak throw NotImplementedException hatası verecektir. Gerçek bir cihaz kullanıyorsanız, bu kodun çalışması gerekir.
        }

        static int PinNumber(char port, byte pin)
        {
            if (port < 'A' || port > 'J')
                throw new ArgumentException();

            return ((port - 'A') * 16) + pin;
        }
    }
}
