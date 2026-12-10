from http import HTTPStatus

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
        if key in self.params: raise ValueError(f"Parameter already exists: {key}")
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

            result = {}
            if HTTPStatus(response.status_code).is_success:
                if response.status_code != HTTPStatus.NO_CONTENT:
                    result = response.json()
            else:
                match response.status_code:
                    case HTTPStatus.BAD_REQUEST:
                        sg.popup_error("Solicitud invalida")
                    case HTTPStatus.UNAUTHORIZED:
                        sg.popup_error("Credenciales invalidas")
                    case HTTPStatus.FORBIDDEN:
                        sg.popup_error("Acceso denegado")
                    case HTTPStatus.NOT_FOUND:
                        sg.popup_error("No encontrado")
                    case HTTPStatus.CONFLICT:
                        sg.popup_error("Usuario duplicado")
                    case HTTPStatus.INTERNAL_SERVER_ERROR:
                        sg.popup_error("Error del servidor")
                    case _:
                        sg.popup_error('Error desconocido.')

            return response.status_code, result
        except requests.exceptions.ConnectionError as _:
            sg.popup_error('Error conectandose al servidor')
            return HTTPStatus.REQUEST_TIMEOUT, {}
