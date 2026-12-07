import PySimpleGUI as sg
from form_manager import Form, change_form, form_loop
from api import APIRequest


class ProductForm(Form):
    def __init__(self, username):
        super().__init__()
        self.username = username
        self.window = sg.Window("", self.__build_layout())

    def handle_event(self, event, values):
        match event:
            case 'Regresar':
                from Forms.main import MainForm
                change_form(MainForm(self.username))

    def __build_layout(self):
        layout = [
            [sg.Button('Regresar')]
        ]

        return layout


if __name__ == '__main__':
    change_form(ProductForm('admin'))
    form_loop()
