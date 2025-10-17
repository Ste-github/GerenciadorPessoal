using MySql.Data;//Import fo MySql
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Crypto.Digests;//Import do MySql - Com métodos do CRUD
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciadorPessoal
{
	internal class DAOTarefas
	{
		public MySqlConnection conexao;
		public string dados;
		public string comando;
		public int i;
		public int contador;
		public string msg;
		public int[] codigo;
		public string[] registrar;
		public string[] prioridade;
		public DateTime[] prazo;
		public string[] lembrete;
		public int[] codigoUsuario;

		public void Inserir(int codigo, string registrar, string prioridade, DateTime prazo, string lembrete, int codigoUsuario)
		{
			try
			{
				dados = $"('{codigo}', '{registrar}', '{prioridade}', '{prazo.ToString("yyyy-MM-dd")}', '{lembrete}', '{codigoUsuario}')";
				comando = $"inser into tarefas (codigo, registrar, prioridade, prazo, lembrete, codigoUsuario) VALUES {dados}";
				MySqlCommand sql = new MySqlCommand(comando, conexao);
				string resultado = "" + sql.ExecuteNonQuery();
				Console.WriteLine($"Tarefa inserida com sucesso! Resultado: {resultado}");
			}
			catch (Exception erro)
			{
				Console.WriteLine($"Algo deu errado!:\n{erro}");
			}
		}

		public void PreencherVetor()
		{
			string query = "select * from tarefas";

			codigo = new int[100];
			registrar = new string[100];
			prioridade = new string[100];
			prazo = new DateTime[100];
			lembrete = new string[100];
			codigoUsuario = new int[100];

			for (i = 0; i < 100; i++)
			{
				codigo[i] = 0;
				registrar[i] = "";
				prioridade[i] = "";
				prazo[i] = new DateTime();
				lembrete[i] = "";
				codigoUsuario[i] = 0;
			}
			//Executar o comando no BD
			MySqlCommand coletar = new MySqlCommand(query, conexao);
			//Leitura dos dados do Banco - Por linha
			MySqlDataReader leitura = coletar.ExecuteReader();

			i = 0;
			contador = 0;
			//Buscar os dados do banco e preencher o vetor

			while (leitura.Read())
			{
				codigo[i] = Convert.ToInt32(leitura["codigo"]);
				registrar[i] = leitura["registrar"] + "";
				prioridade[i] = leitura["prioridade"] + "";
				prazo[i] = new DateTime();
				lembrete[i] = leitura["lembrete"] + "";
				codigoUsuario[i] = 0;
				i++;//Ande pelo vetor
				contador++;//Contar exatamente quantos dados foram inseridos
			}//fim do while

			//Fechar a leitura dos dados com o banco de dados
			leitura.Close();
		}// fim do metodo

		public int QuantidadeDeDados()
		{
			return contador;
		}//fim do método

		public string ConsultarTudo()
		{
			//Preencher o vetor
			PreencherVetor();
			msg = "";//Instanciando a variável
			for (i = 0; i < contador; i++)
			{
				msg += $"\n\nCódigo: {codigo[i]} \nRegistrar: {registrar[i]} \n Prioridade: {prioridade[i]} \nPrazo: {prazo[i]} \nLembrete: {lembrete[i]} \nCódigo CUsuario: {codigoUsuario[i]}";
			}//fim do for
			 //Mostrar todos os dados do BD
			return msg;
		}//fim do método
		public string ConsultarPorCodigo(int codigo)
		{
			PreencherVetor();
			msg = "";
			for (i = 0; i < contador; i++)
			{
				if (this.codigo[i] == codigo)
				{
					msg += $"\n\nCódigo: {this.codigo[i]}  \nRegistrar: {registrar[i]} \n Prioridade: {prioridade[i]} \nPrazo: {prazo[i]} \nLembrete: {lembrete[i]} \nCódigo CUsuario: {codigoUsuario[i]}";
					return msg;
				}//fim do if
			}//fim do método
			return "\n\nCódigo informado não foi encontrado!";
		}//fim do método

		public string ConsultarRegistrar(int codigo)
		{
			PreencherVetor();
			for (i = 0; i < contador; i++)
			{
				if (this.codigo[i] == codigo)
				{
					return registrar[i] + "";
				}//fim do if 
			}//fim do for
			return "Codigo não exite";
		}//fim do método

































	}//fim da classe
}//fim do projeto
