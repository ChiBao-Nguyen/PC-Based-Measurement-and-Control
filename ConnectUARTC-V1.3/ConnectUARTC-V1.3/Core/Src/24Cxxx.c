/*
 * 24Cxxx.c
 *
 *		The library was written by DangTuong.
 *		這個庫是由鄧玉祥撰寫的。
 * 
 * 
 */


#include "main.h"
#include "24Cxxx.h"
#include "stdio.h"
#include "string.h"

extern I2C_HandleTypeDef hi2c1;

char hexStringWrite[10];

void ConvertIntegerToHex(int number, char* hexString) {
    sprintf(hexString, "0x%04X", number);
}

HAL_StatusTypeDef EEPROM_Init(void) {
    if (HAL_I2C_IsDeviceReady(&hi2c1, EEPROM_ADDR, 1, 1000) != HAL_OK) {
        return HAL_ERROR;
    }
    return HAL_OK;
}

HAL_StatusTypeDef EEPROM_WriteByte(uint16_t memAddress, uint8_t data) {
    uint8_t buffer[3];

    buffer[0] = (uint8_t)(memAddress >> 8);
    buffer[1] = (uint8_t)(memAddress & 0xFF);
    buffer[2] = data;

    return HAL_I2C_Master_Transmit(&hi2c1, EEPROM_ADDR, buffer, 3, HAL_MAX_DELAY);
}


HAL_StatusTypeDef EEPROM_ReadByte(uint16_t memAddress, uint8_t* data) {
    uint8_t addr[2];

    addr[0] = (uint8_t)(memAddress >> 8);
    addr[1] = (uint8_t)(memAddress & 0xFF);

    if (HAL_I2C_Master_Transmit(&hi2c1, EEPROM_ADDR, addr, 2, HAL_MAX_DELAY) != HAL_OK) {
        return HAL_ERROR;
    }

    if (HAL_I2C_Master_Receive(&hi2c1, EEPROM_ADDR, data, 1, HAL_MAX_DELAY) != HAL_OK) {
        return HAL_ERROR;
    }

    return HAL_OK;
}

HAL_StatusTypeDef EEPROM_WriteFloat(uint16_t memAddress, float data) {
    uint8_t bytes[4];
    memcpy(bytes, &data, sizeof(float));

    for (uint8_t i = 0; i < 4; i++) {
        if (EEPROM_WriteByte(memAddress + i, bytes[i]) != HAL_OK) {
            return HAL_ERROR;
        }
        HAL_Delay(5);
    }

    return HAL_OK;
}

HAL_StatusTypeDef EEPROM_ReadFloat(uint16_t memAddress, float* data) {
    uint8_t bytes[4];

    for (uint8_t i = 0; i < 4; i++) {
        if (EEPROM_ReadByte(memAddress + i, &bytes[i]) != HAL_OK) {
            return HAL_ERROR;
        }
    }

    memcpy(data, bytes, sizeof(float));

    return HAL_OK;
}
























