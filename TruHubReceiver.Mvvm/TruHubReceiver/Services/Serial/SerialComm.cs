using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO.Ports;
using TruHubReceiver;
namespace TruHubReceiver.Services.Serial
{
    internal class SerialComm
    {
        private static SerialPort _serialPort;

        public bool IsOpen = false;
		public Action<string>? LogCallback { get; set; } 

		public void Init()
        {
         
            _serialPort = new SerialPort
            {
                PortName = "COM4",  // Adjust the COM port as needed
                BaudRate = 9600,
                Parity = Parity.None,
                DataBits = 8,
                StopBits = StopBits.One,
                Handshake = Handshake.None,
                ReadTimeout = 500,
                WriteTimeout = 500
            };
            ClosePort();
            OpenPort();
            // Add a handler for receiving data
            _serialPort.DataReceived += new SerialDataReceivedEventHandler(DataReceivedHandler);


        }

        public void OpenPort()
        {
            try
            {
                LogCallback?.Invoke($"inside openport");
                if (_serialPort.IsOpen)
                {
                    LogCallback?.Invoke($"inside closeport");
                    _serialPort.Close();
                }
                    
                _serialPort.Open();
                Console.WriteLine("Serial port opened.");
				IsOpen =true;
                
            }
            catch (Exception ex)
            {
				LogCallback?.Invoke($"{ex.Message}");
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
				LogCallback?.Invoke($"Data Received: {ex.Message}");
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

        private void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
        {
            SerialPort sp = (SerialPort)sender;
            string data = sp.ReadExisting();
			LogCallback?.Invoke($"Data Received: {data}");
			Console.WriteLine("Data Received: " + data);
        }


    }
}
