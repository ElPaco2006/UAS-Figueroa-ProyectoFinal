import requests
import PySimpleGUI as sg
from urllib.parse import urljoin


class APIRequest:
    BASE_URL = 'http://localhost:5174/api/'

    def __init__(self, url, method):
        self.url = urljoin(self.BASE_URL, url)
        self.params = {}
        self.method = method.upper()

    def add_param(self, key, value):
        if key in self.params:
            raise ValueError(f"Parameter already exists: {key}")

        self.params[key] = value
        return self

    def call(self, throw=False):
        try:
            response = requests.request(
                method=self.method,
                url=self.url,
                json=self.params
            )
            if throw: response.raise_for_status()

            status = response.status_code
            result = None

            if 200 <= status < 300:
                if status != 204:
                    result = response.json()

            elif status == 400:
                sg.popup_error("Solicitud invalida")

            elif status == 401:
                sg.popup_error("Credenciales invalidas")

            elif status == 403:
                sg.popup_error("Acceso denegado")

            elif status == 404:
                sg.popup_error("No encontrado")
            elif status == 409:
                sg.popup_error("Conflicto")
            elif status == 500:
                sg.popup_error("Server error")
            else:
                response.raise_for_status()

            return status, result
        except requests.exceptions.ConnectionError as e:
            sg.popup_error('Error conectandose al servidor')
            return 400, {}
