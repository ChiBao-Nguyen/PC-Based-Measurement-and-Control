/*
 * 24Cxxx.c
 *
 *		The library was written by DangTuong.
 *		這個庫是由鄧玉祥撰寫的。
 * 
 * 
 */

#ifndef INC_24CXXX_H_
#define INC_24CXXX_H_

#include "stm32f1xx_hal.h"
#define EEPROM_ADDR 0xA0

HAL_StatusTypeDef EEPROM_Init(void);

void ConvertIntegerToHex(int number, char* hexString);

HAL_StatusTypeDef EEPROM_WriteByte(uint16_t memAddress, uint8_t data);

HAL_StatusTypeDef EEPROM_ReadByte(uint16_t memAddress, uint8_t* data);

HAL_StatusTypeDef EEPROM_WriteFloat(uint16_t memAddress, float data);

HAL_StatusTypeDef EEPROM_ReadFloat(uint16_t memAddress, float* data);

#endif /* INC_24CXXX_H_ */
