using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using MQTTnet;
using MQTTnet.Client;
using System.Diagnostics;

namespace BIZ.Services
{
    /// <summary>
    /// Servicio para gestionar la conexión, suscripción y publicación de mensajes MQTT.
    /// Permite enviar y recibir mensajes, así como manejar eventos de conexión y desconexión.
    /// </summary>
    public class MqttService
    {
        /// <summary>
        /// Dirección del servidor MQTT.
        /// </summary>
        public string MqttServer { get; private set; }

        /// <summary>
        /// Tópico MQTT al que se suscribe o publica.
        /// </summary>
        public string MqttTopic { get; private set; }

        /// <summary>
        /// Puerto del servidor MQTT.
        /// </summary>
        public int MqttPort { get; private set; }

        /// <summary>
        /// Identificador único del cliente MQTT.
        /// </summary>
        public string NombreCliente { get; private set; }

        /// <summary>
        /// Número total de eventos (mensajes) recibidos.
        /// </summary>
        public long EventosTotales { get; private set; }

        /// <summary>
        /// Número de veces que se ha alcanzado el máximo de eventos (por desbordamiento de long).
        /// </summary>
        public long MaxEventos { get; private set; }

        /// <summary>
        /// Número de desconexiones detectadas.
        /// </summary>
        public long NumDesconexiones { get; set; }

        IMqttClient mqttClient;
        MqttClientOptions options;
        MqttFactory factory;
        DateTime inicio;

        /// <summary>
        /// Evento que se dispara cuando se recibe un mensaje MQTT.
        /// </summary>
        public event EventHandler<MensajeMqtt> MensajeRecibido;

        /// <summary>
        /// Evento que se dispara cuando el cliente se conecta exitosamente al broker MQTT.
        /// </summary>
        public event EventHandler Conectado;

        /// <summary>
        /// Evento que se dispara cuando el cliente se desconecta del broker MQTT.
        /// </summary>
        public event EventHandler Desconectado;

        /// <summary>
        /// Evento que se dispara cuando ocurre un error en la conexión o comunicación MQTT.
        /// </summary>
        public event EventHandler<string> Error;

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="MqttService"/> con los parámetros de conexión.
        /// </summary>
        /// <param name="mqttServer">Dirección del servidor MQTT.</param>
        /// <param name="mqttPort">Puerto del servidor MQTT.</param>
        public MqttService(string mqttServer, int mqttPort)
        {
            MqttServer = mqttServer;
            MqttPort = mqttPort;
            EventosTotales = 0;
            MaxEventos = 0;
            NumDesconexiones = 0;
            NombreCliente = Guid.NewGuid().ToString().Substring(24);

            factory = new MqttFactory();
            mqttClient = factory.CreateMqttClient();
            mqttClient.ConnectedAsync += MqttClient_ConnectedAsync;
            mqttClient.DisconnectedAsync += MqttClient_DisconnectedAsync;
            mqttClient.ApplicationMessageReceivedAsync += MqttClient_ApplicationMessageReceivedAsync;
            inicio = DateTime.Now;
            options = new MqttClientOptionsBuilder()
               .WithTcpServer(mqttServer, mqttPort)
               .WithClientId(NombreCliente)
               .WithCleanSession(false)
               .Build();
        }

        /// <summary>
        /// Publica un mensaje en el tópico especificado.
        /// </summary>
        /// <param name="topic">Tópico de destino.</param>
        /// <param name="mensaje">Mensaje a enviar.</param>
        public async void EnviarMensaje(string topic, string mensaje)
        {
            await mqttClient.PublishAsync(new MqttApplicationMessage()
            {
                Topic = topic,
                Payload = Encoding.UTF8.GetBytes(mensaje)
            }, CancellationToken.None);
        }

        /// <summary>
        /// Conecta el cliente al broker MQTT.
        /// </summary>
        /// <returns>Devuelve <c>true</c> si la conexión fue exitosa, <c>false</c> en caso de error.</returns>
        public async Task<bool> ConectarMQTT()
        {
            try
            {
                if (!mqttClient.IsConnected)
                {
                    Debug.WriteLine($"{DateTime.Now.ToString()}: Conectando a MQTT Server:{MqttServer} Puerto:{MqttPort}...");
                    await mqttClient.ConnectAsync(options, CancellationToken.None);
                    while (!mqttClient.IsConnected)
                    {
                        Thread.Sleep(10);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Error?.Invoke(this, ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Se suscribe al tópico MQTT especificado.
        /// </summary>
        /// <param name="topic">Tópico al que suscribirse.</param>
        /// <returns>Devuelve <c>true</c> si la suscripción fue exitosa, <c>false</c> en caso contrario.</returns>
        public async Task<bool> Suscribirse(string topic)
        {
            if (mqttClient.IsConnected)
            {
                var suscripcionOptions = factory.CreateSubscribeOptionsBuilder().WithTopicFilter(f => { f.WithTopic(topic); }).Build();
                var resonse = await mqttClient.SubscribeAsync(suscripcionOptions, CancellationToken.None);
                return (int)resonse.Items.FirstOrDefault().ResultCode < 10;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// Desconecta el cliente del broker MQTT.
        /// </summary>
        public void Desconectar()
        {
            if (mqttClient.IsConnected)
            {
                mqttClient.DisconnectAsync();
            }
        }

        /// <summary>
        /// Muestra un resumen de la actividad del cliente MQTT en la salida de depuración.
        /// </summary>
        public void MostrarResumen()
        {
            Debug.WriteLine($"Total de elementos: {MaxEventos * long.MaxValue + EventosTotales} en {(DateTime.Now - inicio).ToString()} con {NumDesconexiones} desconexiones.");
        }

        // Métodos privados para el manejo de eventos internos

        private Task MqttClient_ApplicationMessageReceivedAsync(MqttApplicationMessageReceivedEventArgs arg)
        {
            EventosTotales++;
            if (EventosTotales == long.MaxValue)
            {
                EventosTotales = 1;
                MaxEventos++;
            }
            if (EventosTotales % 1000 == 0)
            {
                Console.WriteLine(EventosTotales);
            }
            MensajeRecibido?.Invoke(this, new MensajeMqtt(arg.ApplicationMessage.Topic, Encoding.UTF8.GetString(arg.ApplicationMessage.Payload)));

            return Task.CompletedTask;
        }

        private Task MqttClient_DisconnectedAsync(MqttClientDisconnectedEventArgs arg)
        {
            Desconectado?.Invoke(this, null);
            NumDesconexiones++;
            Debug.WriteLine($"{DateTime.Now.ToString()}: Desconectado!!, reconectando...");
            // ConectarMQTT();

            return Task.CompletedTask;
        }

        private Task MqttClient_ConnectedAsync(MqttClientConnectedEventArgs arg)
        {
            Debug.WriteLine($"{DateTime.Now.ToString()}: Conectado a MQTT !!!");
            Conectado?.Invoke(this, null);
            return Task.CompletedTask;
        }
    }

    /// <summary>
    /// Representa un mensaje recibido a través de MQTT.
    /// </summary>
    public class MensajeMqtt
    {
        /// <summary>
        /// Tópico del mensaje recibido.
        /// </summary>
        public string Topico { get; set; }

        /// <summary>
        /// Contenido del mensaje recibido.
        /// </summary>
        public string Mensaje { get; set; }

        /// <summary>
        /// Inicializa una nueva instancia de <see cref="MensajeMqtt"/>.
        /// </summary>
        /// <param name="topico">Tópico del mensaje.</param>
        /// <param name="mensaje">Contenido del mensaje.</param>
        public MensajeMqtt(string topico, string mensaje)
        {
            Topico = topico;
            Mensaje = mensaje;
        }
    }
}
