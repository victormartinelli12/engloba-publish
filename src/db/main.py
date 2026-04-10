import requests

def read_cities(url: str):
    response = requests.get(url)
    cities = response.json()

    for city in cities:
        yield city.get("nome")

req = "https://servicodados.ibge.gov.br/api/v1/localidades/estados/RJ/municipios"

city_gen = read_cities(req)

for _ in range(5):
    print(next(city_gen))
