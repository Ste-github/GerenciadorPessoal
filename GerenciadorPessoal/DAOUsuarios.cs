using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data;//Import fo MySql
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Crypto.Digests;//Import do MySql - Com métodos do CRUD

namespace GerenciadorPessoal
{
	internal class DAOUsuarios
	{
		public MySqlConnection conexao; 
		public string dados;
		public string comando;
		public string msg;
		public int i;
		public int contador;
		public int[] codigo;
		public string[] nome;
		public string[] email;
		public string[] senha;

		public void Inserir(int codigo, string nome, string email, string senha)
		{
			try
			{
				
				dados = $"('','{codigo}','{nome}','{email}','{senha}')";
				comando = $"Insert into usuarios (codigo, nome, email, senha) values{dados}";
				//Lançar os dados no banco
				MySqlCommand sql = new MySqlCommand(comando, conexao);
				string resultado = "" + sql.ExecuteNonQuery();// Comando de inserção/Ações
				Console.WriteLine($"Inserido com sucesso! {resultado}");//Visualização do resultado
			}
			catch (Exception erro)
			{
				Console.WriteLine($"Algo deu Errado!\n\n {erro}");
			}//fim do catch
		}//fim do inserir
		public DAOUsuarios()
		{
			//Conectar com o banco
			conexao = new MySqlConnection("server=localhost;DataBase=gerenciadorpessoal;Uid=root;Password=;Convert Zero DateTime=True");
			try
			{
				conexao.Open();//Tenta abrir a conexao com o Banco de Dados
				Console.WriteLine("Conectado Sucesso!");
			}
			catch (Exception erro)
			{
				Console.WriteLine($"Algo deu errado!\n\n {erro}");
				conexao.Close();//Fechar a conexao
			}//fim do try_catch
		}//fim do construtor

		public void PreencherVetor()
		{
			string query = "select * from Usuarios";//Comando SQL para acesso aos dados
												 //Instanciar os vetores
			codigo = new int[100];
			nome = new string[100];
			email = new string[100];
			senha = new string[100];
			
			//Reafirmar que eu quero preencher com 0 e "" os vetores
			for (i = 0; i < 100; i++)
			{
				codigo[i] = 0;
				nome[i] = "";
				email[i] = "";
				senha[i] = "";

			}//fim do for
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
				nome[i] =leitura["nome"] + "";
				email[i] = leitura["email"] + "";
				senha[i] = leitura["senha"] + "";	
				i++;//Ande pelo vetor
				contador++;//Contar exatamente quantos dados foram inseridos
			}//fim do while

			//Fechar a leitura dos dados com o banco de dados
			leitura.Close();
		}//fim do preencher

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
				msg += $"\n\nCódigo: {codigo[i]} \nNome: {nome[i]}\n Email: {email[i]} \nSenha: {senha[i]}";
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
					msg += $"\n\nCódigo: {this.codigo[i]} \nNome: {nome[i]}\n Email: {email[i]} \nSenha: {senha[i]}";
					return msg;
				}//fim do if
			}//fim do método
			return "\n\nCódigo informado não foi encontrado!";
		}//fim do método


		public string ConsultarEmail(int codigo)
		{
			PreencherVetor();
			for (i = 0; i < contador; i++)
			{
				if (this.codigo[i] == codigo)
				{
					return email[i] + "";
				}//fim do if 
			}//fim do for
			return "Codigo não exite";
		}//fim do método

		public string ConsultarNome(int codigo)
		{
			PreencherVetor();
			for (i = 0; i < contador; i++)
			{
				if (this.codigo[i] == codigo)
				{
					return nome[i] + "";
				}//fim do if 
			}//fim do for
			return "Codigo não exite";
		}//fim do método

		public string Atualizar(int codigo, string campo, int novoDado)
		{
			try
			{
				string query = $"update usuarios set {campo} = '{novoDado}' where codigo = '{codigo}'";
				//Executar o comando
				MySqlCommand sql = new MySqlCommand(query, conexao);
				string resultado = "" + sql.ExecuteNonQuery();
				return resultado + " dado atualizado com sucesso!";
			}
			catch (Exception erro)
			{
				return $"\nAlgo deu errado!\n\n {erro}";
			}
		}//fim do método int
		public string Deletar(int codigo)
		{
			try
			{
				string query = $"delete from usuarios where codigo = '{codigo}'";
				MySqlCommand sql = new MySqlCommand(query, conexao);
				string resultado = "" + sql.ExecuteNonQuery();
				return resultado + " dado excluído!";
			}
			catch (Exception erro)
			{
				return $"Algo deu errado\n\n {erro}";
			}
		}


	}//fim da classe 
}// fim do projeto
