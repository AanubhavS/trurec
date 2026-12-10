using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO.Ports;

namespace TruecastSender
{
    internal class SerialComm
    {
        private static SerialPort _serialPort;

        public bool IsOpen = false;

        public void Init()
        {
            _serialPort = new SerialPort
            {
                PortName = "COM3",  // Adjust the COM port as needed
                BaudRate = 9600,
                Parity = Parity.None,
                DataBits = 8,
                StopBits = StopBits.One,
                Handshake = Handshake.None,
                ReadTimeout = 500,
                WriteTimeout = 500
            };

            // Add a handler for receiving data
            _serialPort.DataReceived += new SerialDataReceivedEventHandler(DataReceivedHandler);


        }

        public void OpenPort()
        {
            try
            {
                _serialPort.Open();
                Console.WriteLine("Serial port opened.");
                IsOpen=true;
                
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public void WriteData(string data)
        {
            try
            {


                // Write data to the serial port
                if (_serialPort.IsOpen)
                {
                    Console.WriteLine("Writing to the port...");
                    _serialPort.WriteLine(data);
                }

               
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }


        public void ClosePort()
        {
            if (_serialPort.IsOpen)
            {
                _serialPort.Close();
                Console.WriteLine("Serial port closed.");
            }
        }

        private static void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
        {
            SerialPort sp = (SerialPort)sender;
            string data = sp.ReadExisting();
            Console.WriteLine("Data Received: " + data);
        }


    }
}
